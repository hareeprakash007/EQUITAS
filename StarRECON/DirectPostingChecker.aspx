<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master" CodeBehind="DirectPostingChecker.aspx.cs" Inherits="StarRECON.DirectPostingChecker" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
    function Search_Gridview(strKey) {
        var strGV = '<%= grvdirectposting.ClientID %>'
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
    <script language="javascript" type="text/javascript">
        function SelectSingleRadiobutton(rdbtnid) {
            var rdBtn = document.getElementById(rdbtnid);
            var rdBtnList = document.getElementsByTagName("input");
            for (i = 0; i < rdBtnList.length; i++) {
                if (rdBtnList[i].type == "radio" && rdBtnList[i].id != rdBtn.id) {
                    rdBtnList[i].checked = false;
                }
            }
        }
</script>
 <script type="text/javascript">
     function pageLoad() {
         $("#<%= btnSave.ClientID %>").click(function () {
             if ($('#<%= btnSave.ClientID %>').val() == "Reconciliation") {
                 if (confirm("Are you Sure Posting ?")) {
                     return true;
                 }
                 else {
                     return false;
                 }
             }
         });

         $("#<%= txtfromdate.ClientID %>").unbind();
         $("#<%= txtfromdate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= Txttodate.ClientID %>").datepicker("option", "minDate", selectedDate);
                }
            });
         $("#<%= Txttodate.ClientID %>").unbind();
         $("#<%= Txttodate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtfromdate.ClientID %>").datepicker("option", "maxDate", selectedDate);
                }
            });

         $("#<%= btnsearch.ClientID %>").click(function () {
             var Msg = '';
             var count = 1;
             if ($('#<%=ddlFinName.ClientID %>').val() == "0") {
                 Msg = Msg + count + '.Select Financial Name..!' + '\n';
                 count++;
             }
             if ($('#<%=txtfromdate.ClientID%>').val().trim() == "") {
                 Msg = Msg + count + '.Enter From  Date..!' + '\n';
                 count++;
             }
             if ($('#<%=Txttodate.ClientID%>').val().trim() == "") {
                 Msg = Msg + count + '.Enter To Date..!' + '\n';
                 count++;
             }
             if ($('#<%=ddlFinName.ClientID %>').val() == "0") {
                 Msg = Msg + count + '.Select Financial Name..!' + '\n';
                 count++;
             }






             if (Msg != '') {
                 alert(Msg);
                 return false;
             }
             else
                 return true;
         });

     }

     function disableautocompletion(id) {
         var catchControl = document.getElementById(id);
         catchControl.setAttribute("autocomplete", "off");
     }

     function IsAlphaNumericc(e) {
         var keyCode = e.keyCode == 0 ? e.charCode : e.keyCode;
         var ret = ((keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) || (specialKeys.indexOf(e.keyCode) != -1 && e.charCode != e.keyCode));
         //            document.getElementById("error").style.display = ret ? "none" : "inline";
         //            return ret;

         if (ret == false) {
             return false;
         }
         //alert(ret);
     }

    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <contenttemplate>
            <table class="ContainerWrapper" style="height: 100%; width: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Direct Posting Checker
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
                                                <div style="width: 100%; height: 100%;">
                                                    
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
                                                                                                            <asp:Label ID="lblFinName" runat="server" Text="Financial Name" CssClass="lbl" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:DropDownList ID="ddlFinName" runat="server" Width="155px" CssClass="ddl" ToolTip="Financial Name"
                                                                                                                AutoPostBack="True" 
                                                                                                               >
                                                                                                            </asp:DropDownList>
                                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                * </font>
                                                                                                        </td>
                                                                                                    </tr>                                                                                                   
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblFromdate" runat="server" Text="Reg From Date"  CssClass="lbl"
                                                                                                                ForeColor="Black"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtfromdate" runat="server" ToolTip="txtfromdate" CssClass="txt" AutoCompleteType="Disabled">
                                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">* </font>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblTodate" runat="server" Text="Reg To Date" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="Txttodate" runat="server" ToolTip="Txttodate" CssClass="txt" AutoCompleteType="Disabled">
                                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">* </font>
                                                                                                        </td>
                                                                                                    </tr> 
                                                                                                    <tr >
                                                                                                        <td>                                                                                                        
                                                                                                            <asp:Label ID="lblstatus" runat="server"  Text="Status" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>                                                                                                            
                                                                                                            <asp:DropDownList ID="Dropstatus" runat="server" Width="155px" CssClass="ddl" ToolTip="Device Type" >
                                                                                                            <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                                                            <asp:ListItem Value="P" Text="Pending"></asp:ListItem>
                                                                                                            <asp:ListItem Value="A" Text="Approved"></asp:ListItem> 
                                                                                                            <asp:ListItem Value="R" Text="Rejected"></asp:ListItem>                                                                                     
                                                                                                            </asp:DropDownList>
                                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">* </font>                                                                                                        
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
                                                                                        <td colspan="3" align="center">                                                                                                                                                                                                                                                                                    
                                                                                            <asp:Button ID="btnsearch"  OnClick="btnsearch_Click" runat="server" Text="Search" CssClass="bluebtn"
                                                                                                BackColor="Transparent" BorderStyle="None"
                                                                                                BorderColor="Transparent"></asp:Button>                                                                                            
                                                                                            
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                    <td colspan="4" align="center">
                                                                    <asp:Label ID="Lblsearch" CssClass="search" Font-Bold="true" Font-Size="Medium" ForeColor="Brown" Text="Search" runat="server" ></asp:Label>
                                                                    <asp:TextBox ID="txtSearch" runat="server"  CssClass="search" onkeyup="Search_Gridview(this)"></asp:TextBox><br />
                                                                    </td>
                                                                    </tr>
                                                                        <tr>
                                                                            <td align="center">
                                                                                <div id="divCurrencyGrid" runat="server" style="overflow: auto; width: 950px; height: 185px; position: relative;">
                                                                                    <asp:GridView ID="grvdirectposting" EmptyDataText="No Records Found" runat="server"  OnRowDataBound="grvdirectposting_OnRowDataBound"  OnRowCommand="grvdirectposting_RowCommand"
                                                                                        CssClass="mGrid" AutoGenerateColumns="False" Width="900px" Height="80px" GridLines="Vertical" DataKeyNames="POSTING_ID" OnRowDeleting="grvdirectposting_RowDeleting">
                                                                                        <Columns>
                                                                                            <asp:TemplateField HeaderText="Select">
                                                                                            <ItemTemplate>
                                                                                             <asp:RadioButton ID="rbView" ToolTip="View Transaction Details" runat="server" OnClick="javascript:SelectSingleRadiobutton(this.id)" AutoPostBack="true"
                                                                        OnCheckedChanged="rbView_OnCheckChanged" />
                                                                                            </ItemTemplate>
                                                                                            </asp:TemplateField>  
                                                                                            <asp:CommandField HeaderText="Select" Visible="false" ShowHeader="True" ShowSelectButton="True" />
                                                                                            <asp:TemplateField HeaderText="Download File">
                                                                                            <ItemTemplate>
                                                                                            <asp:LinkButton ID="lnkDOWNLOAD" runat="server" CommandName="DownloadBaseIIFile">Download</asp:LinkButton>
                                                                                            </ItemTemplate>
                                                                                            </asp:TemplateField>                                                                                                                                                                                      
                                                                                            <asp:BoundField DataField="POSTING_ID" SortExpression="POSTING_ID" HeaderText="POSTING_ID">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="POST_FRM_DATE" SortExpression="POST_FRM_DATE" HeaderText="POST_FRM_DATE"  DataFormatString = "{0:dd-MMM-yy}">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="POST_TO_DATE" SortExpression="POST_TO_DATE" HeaderText="POST_TO_DATE" DataFormatString = "{0:dd-MMM-yy}">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="POST_GENERATE_DATE" SortExpression="POST_GENERATE_DATE" HeaderText="POST_GENERATE_DATE"  DataFormatString = "{0:dd-MMM-yy}">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="POST_AUTHORIZE_DATE" SortExpression="POST_AUTHORIZE_DATE" HeaderText="POST_AUTHORIZE_DATE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="FILE_NAME" SortExpression="FILE_NAME" HeaderText="FILE_NAME">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="NETWORK_NAME" SortExpression="NETWORK_NAME" HeaderText="NETWORK_NAME">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="DEVICE_TYPE" SortExpression="DEVICE_TYPE" HeaderText="DEVICE_TYPE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="DEBIT_AMOUNT" SortExpression="DEBIT_AMOUNT" HeaderText="DEBIT_AMOUNT">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="CREDIT_AMOUNT" SortExpression="CREDIT_AMOUNT" HeaderText="CREDIT_AMOUNT">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="STATUS">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="ERROR_STATUS" SortExpression="ERROR_STATUS" HeaderText="ERROR_STATUS">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="MAKER_ID">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="CREATED_DATE" DataFormatString = "{0:dd-MMM-yy}">
                                                                                            </asp:BoundField>
                                                                                             <asp:BoundField DataField="TXN_TYPE" SortExpression="TXN_TYPE" HeaderText="TXN_TYPE" DataFormatString = "{0:dd-MMM-yy}">
                                                                                            </asp:BoundField> 
                                                                                            <asp:BoundField DataField="CBS_REFERENCE" SortExpression="CBS_REFERENCE" HeaderText="CBS_REFERENCE" DataFormatString = "{0:dd-MMM-yy}">
                                                                                            </asp:BoundField> 
                                                                                            <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID" HeaderText="CHECKER_ID" >
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="AUTHORIZE_DATE" >
                                                                                            </asp:BoundField>  
                                                                                            <asp:TemplateField HeaderText="CBS Status">
                                                                                            <ItemTemplate>
                                                                                            <asp:LinkButton ID="lnkcbsstatus" runat="server" CommandName="CbsStatus">CBS_STATUS</asp:LinkButton>
                                                                                            </ItemTemplate>
                                                                                            </asp:TemplateField>  
                                                                                            <asp:TemplateField HeaderText="Download Excel File">
                                                                                            <ItemTemplate>
                                                                                            <asp:LinkButton ID="lnkDOWNLOADexcel" runat="server" CommandName="DownloadExcelIFile">Download EXCEL</asp:LinkButton>
                                                                                            </ItemTemplate>
                                                                                            </asp:TemplateField>                                                                                          
                                                                                        </Columns>
                                                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                        <RowStyle CssClass="td" Wrap="True" />
                                                                                        <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                                                    </asp:GridView>
                                                                                </div>
                                                                            </td>
                                                                        </tr>
                                                                           <tr>
                                                                                     
                                                                                    <td align="center">
                                                            <div id="div2" style="overflow: auto; position: relative; left: 2PX; width: 820px;
                                                                height: 200px; text-align: left;">                                                                                
                                                                                     <asp:GridView ID="Gridtxn" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                                        CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found"  
                                                          >
                                                        <HeaderStyle Wrap="false" />
                                                        <Columns>                                                      
                                                            <asp:TemplateField HeaderText="SNO" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="SNO" runat="server" Text='<%# Eval("SNO") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField>
                                                             <asp:TemplateField HeaderText="DR_CR" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="DR_CR" runat="server" Text='<%# Eval("DR_CR") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="BR_CODE" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="BR_CODE" runat="server" Text='<%# Eval("BR_CODE") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="ACORGL" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="ACORGL" runat="server" Text='<%# Eval("ACORGL") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="ACCOUNT" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="ACCOUNT" runat="server" Text='<%# Eval("ACCOUNT") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="CCY" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="CCY" runat="server" Text='<%# Eval("CCY") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="AMOUNT" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="AMOUNT" runat="server" Text='<%# Eval("AMOUNT") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="INSTRUMENT_NO" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="INSTRUMENT_NO" runat="server" Text='<%# Eval("INSTRUMENT_NO") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField>
                                                             <asp:TemplateField HeaderText="TXN_CODE" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="TXN_CODE" runat="server" Text='<%# Eval("TXN_CODE") %>' />
                                                                  </ItemTemplate>                                                                                                                                 
                                                             </asp:TemplateField>
                                                             <asp:TemplateField HeaderText="LCY_AMOUNT" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="LCY_AMOUNT" runat="server" Text='<%# Eval("LCY_AMOUNT") %>' />
                                                                  </ItemTemplate>                                                                                                                                 
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="ADDL_TEXT" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="ADDL_TEXT" runat="server" Text='<%# Eval("ADDL_TEXT") %>' />
                                                                  </ItemTemplate>                                                                                                                                 
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="CUSTOMER" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="CUSTOMER" runat="server" Text='<%# Eval("CUSTOMER") %>' />
                                                                  </ItemTemplate>                                                                                                                                 
                                                             </asp:TemplateField> 
                                                              <asp:TemplateField HeaderText="EXCH_RATE" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="EXCH_RATE" runat="server" Text='<%# Eval("EXCH_RATE") %>' />
                                                                  </ItemTemplate>                                                                                                                                 
                                                             </asp:TemplateField>                                                                                                                        
                                                        </Columns>
                                                        <FooterStyle Font-Bold="True" ForeColor="Teal" BackColor="DarkGray"></FooterStyle>
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                    </asp:GridView>   
                                                     </div>
                                                     </td>
                                                    
                                                                                    
                                                                                    </tr>  
                                                                        <tr>
                                                                                        <td colspan="3" align="center">
                                                                                                                                                                                                                                                                                    
                                                                                            <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="server" Text="Authorize" CssClass="bluebtn"
                                                                                                BackColor="Transparent" BorderStyle="None"
                                                                                                BorderColor="Transparent"></asp:Button>                                                                                            
                                                                                            <asp:Button ID="btnCancel"  runat="server" Text="Reject" OnClick="btnCancel_Click"
                                                                                                CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                            </asp:Button>
                                                                                            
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
         <Triggers>
            
            <asp:PostBackTrigger ControlID="grvdirectposting" />
         </Triggers>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfUpdateId" runat="server" />
    <asp:HiddenField ID="SrcIsSuccess" runat="server" />
    <asp:HiddenField ID="DesIsSuccess" runat="server" />
</asp:Content>
