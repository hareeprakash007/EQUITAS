<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="CBSDirectPosting.aspx.cs" Inherits="StarRECON.CBSDirectPosting" %>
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
 <script type="text/javascript">
     function pageLoad() {
         $("#<%= btnSave.ClientID %>").click(function () {
             if ($('#<%= btnSave.ClientID %>').val() == "Reconciliation") {
                 if (confirm("Are you Sure Posting ?")) 
                 {
                     return true;
                 }
                 else 
                 {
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

            $("#<%= btnSave.ClientID %>").click(function () {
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
                if ($('#<%=Dropnetwork.ClientID %>').val() == "0") {
                    Msg = Msg + count + '.Select Network Name..!' + '\n';
                    count++;
                }
                if ($('#<%=dropacqiss.ClientID %>').val() == "0") {
                    Msg = Msg + count + '.Select ACQ_ISS FLAG..!' + '\n';
                    count++;
                }
                if ($('#<%=Dropdevicetype.ClientID %>').val() == "0") {
                    if ($('#<%=Dropnetwork.ClientID %>').val() == "5") {
                        Msg = Msg + count + '.Select Device Type..!' + '\n';
                        count++;
                    }
                    if ($('#<%=Dropnetwork.ClientID %>').val() == "6") {
                        Msg = Msg + count + '.Select Device Type..!' + '\n';
                        count++;
                    }
                    if ($('#<%=Dropnetwork.ClientID %>').val() == "7") {
                        Msg = Msg + count + '.Select Device Type..!' + '\n';
                        count++;
                    }                    
                }
                if ($('#<%=DropRetation.ClientID %>').val() == "0") {
                    if ($('#<%=Dropnetwork.ClientID %>').val() == "9") {
                        Msg = Msg + count + '.Select ACQ_ISS FLAG..!' + '\n';
                        count++;
                    }
                }
                if ($('#<%=Droppostingtype.ClientID %>').val() == "0") {
                    if ($('#<%=Dropnetwork.ClientID %>').val() == "5") {
                        Msg = Msg + count + '.Select Posting Type..!' + '\n';
                        count++;
                    }
                }
                if ($('#<%=Dropdevicetype.ClientID %>').val() == "2") {
                    if ($('#<%=Droptxntype.ClientID %>').val() == "123") {
                        Msg = Msg + count + '.Select Transcation Type..!' + '\n';
                        count++;
                    }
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
                        Direct Posting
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
                                                                                                            <asp:Label ID="lblFromdate" runat="server" Text="From Date"  CssClass="lbl"
                                                                                                                ForeColor="Black"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtfromdate" runat="server" ToolTip="txtfromdate" CssClass="txt" AutoCompleteType="Disabled">
                                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">* </font>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblTodate" runat="server" Text="To Date" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="Txttodate" runat="server" ToolTip="Txttodate" CssClass="txt" AutoCompleteType="Disabled">
                                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">* </font>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td>                                                                                                        
                                                                                                            <asp:Label ID="lblnetworkName" runat="server" Text="Network Name" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>                                                                                                           
                                                                                                            <asp:DropDownList ID="Dropnetwork" runat="server" Width="155px" CssClass="ddl" ToolTip="Network Name" OnSelectedIndexChanged="Dropnetwork_SelectedIndexChanged" AutoPostBack="true" >
                                                                                                            <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                                                            <asp:ListItem  Value="1" Text="CBE"></asp:ListItem>
                                                                                                            <asp:ListItem Value="5"  Text="VISA"></asp:ListItem>
                                                                                                            <asp:ListItem Value="6"  Text="MASTER"></asp:ListItem>
                                                                                                            <asp:ListItem Value="7"  Text="CUP"></asp:ListItem>
                                                                                                            <asp:ListItem Value="3" Text="PSS-OFFUS"></asp:ListItem>  
                                                                                                            <asp:ListItem Value="8" Text="ENS"></asp:ListItem>  
                                                                                                            <asp:ListItem Value="2" Text="NIB"></asp:ListItem>
                                                                                                            <asp:ListItem Value="9" Text="CBO"></asp:ListItem>
                                                                                                            <asp:ListItem Value="10" Text="BIB"></asp:ListItem>
                                                                                                            <asp:ListItem Value="11" Text="ADIB"></asp:ListItem>
                                                                                                            <asp:ListItem Value="12" Text="AIB"></asp:ListItem>
                                                                                                                                                                                                                      
                                                                                                            </asp:DropDownList>
                                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">* </font>                                                                                                       
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td>                                                                                                        
                                                                                                            <asp:Label ID="lblacqiss" runat="server" Text="ACQ_ISS" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>                                                                                                           
                                                                                                            <asp:DropDownList ID="dropacqiss" runat="server" Width="155px" CssClass="ddl" ToolTip="ACQ_ISS_FLAG">
                                                                                                            <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                                                            <asp:ListItem Text="A"></asp:ListItem>
                                                                                                            <asp:ListItem Text="I"></asp:ListItem>
                                                                                                            </asp:DropDownList>
                                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">* </font>                                                                                                      
                                                                                                        </td>
                                                                                                    </tr>                                                                                                    
                                                                                                  <tr>
                                                                                                        <td>                                                                                                        
                                                                                                            <asp:Label ID="lbldevicetye" runat="server" Text="Device Type" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>                                                                                                            
                                                                                                            <asp:DropDownList ID="Dropdevicetype" runat="server" Width="155px" CssClass="ddl" ToolTip="Device Type" OnSelectedIndexChanged="Dropdevicetype_SelectedIndexChanged" AutoPostBack="true">
                                                                                                            <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                                                            <asp:ListItem Value="1" Text="ATM"></asp:ListItem>
                                                                                                            <asp:ListItem Value="2" Text="POS"></asp:ListItem>
                                                                                                            </asp:DropDownList>
                                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">* </font>                                                                                                        
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td>                                                                                                        
                                                                                                            <asp:Label ID="Label3" runat="server" Text="Txn Type" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>                                                                                                            
                                                                                                            <asp:DropDownList ID="Droptxntype" runat="server" Width="155px" CssClass="ddl" ToolTip="Txn Type">
                                                                                                            <asp:ListItem Value="123" Text="----Select----"></asp:ListItem>
                                                                                                            <asp:ListItem value="0" Text="Purchase"></asp:ListItem>
                                                                                                            <asp:ListItem value="17" Text="Cash Advance"></asp:ListItem>
                                                                                                            </asp:DropDownList>
                                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">* </font>                                                                                                        
                                                                                                        </td>
                                                                                                    </tr>  
                                                                                                    <tr>
                                                                                                        <td>                                                                                                        
                                                                                                            <asp:Label ID="Label1" runat="server" Text="Retantion" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>                                                                                                            
                                                                                                            <asp:DropDownList ID="DropRetation" runat="server" Width="155px" CssClass="ddl" ToolTip="Device Type">
                                                                                                            <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                                                            <asp:ListItem Text="YES"></asp:ListItem>
                                                                                                            <asp:ListItem Text="NO"></asp:ListItem>
                                                                                                            </asp:DropDownList>
                                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">* </font>                                                                                                        
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td>                                                                                                        
                                                                                                            <asp:Label ID="Label2" runat="server" Text="POSTING TYPE" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>                                                                                                            
                                                                                                            <asp:DropDownList ID="Droppostingtype" runat="server" Width="155px" CssClass="ddl" ToolTip="Device Type">
                                                                                                            <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                                                            <asp:ListItem Text="USD"></asp:ListItem>
                                                                                                            <asp:ListItem Text="ETB"></asp:ListItem>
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
                                                                                            <asp:Button ID="Btnexport" OnClick="Btnexport_Click" runat="server" Text="EXCEL" CssClass="bluebtn" 
                                                                                                BackColor="Transparent"  
                                                                                                BorderColor="Transparent"></asp:Button>
                                                                                                </td>
                                                                                    </tr>                                                                                   
                                                                                    <tr>
                                                                                        <td colspan="3" align="center">
                                                                                                                                                                                                                                                                                    
                                                                                            <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="server" Text="Save" CssClass="bluebtn"
                                                                                                BackColor="Transparent" BorderStyle="None"
                                                                                                BorderColor="Transparent"></asp:Button>                                                                                            
                                                                                            <asp:Button ID="btnCancel"  runat="server" Text="Cancel"
                                                                                                CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                            </asp:Button>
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
                                                                                    <asp:GridView ID="grvdirectposting" EmptyDataText="No Records Found" runat="server"  OnRowDataBound="grvdirectposting_OnRowDataBound" 
                                                                                        CssClass="mGrid" AutoGenerateColumns="False" Width="900px" Height="80px" GridLines="Vertical" DataKeyNames="SNO">
                                                                                        <Columns>
                                                                                           <asp:BoundField DataField="BRANCH_CODE" SortExpression="BRANCH_CODE" HeaderText="BRANCH_CODE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="BATCH_NO" SortExpression="BATCH_NO" HeaderText="BATCH_NO">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="DR_AMOUNT" SortExpression="DR_AMOUNT" HeaderText="DR_AMOUNT">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="CR_AMOUNT" SortExpression="CR_AMOUNT" HeaderText="CR_AMOUNT">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="DEVICE_TYPE" SortExpression="DEVICE_TYPE" HeaderText="DEVICE_TYPE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="FROM_TXN_DATE" SortExpression="FROM_TXN_DATE" HeaderText="FROM_TXN_DATE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="TO_TXN_DATE" HeaderText="TO_TXN_DATE" SortExpression="TO_TXN_DATE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="MSG_ID" HeaderText="MSG_ID" SortExpression="MSG_ID">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="CREATED_DATE" HeaderText="CREATED_DATE" SortExpression="CREATED_DATE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="ERROR_DETAILS" HeaderText="ERROR_DETAILS" SortExpression="ERROR_DETAILS">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="ACQ_ISS" HeaderText="ACQ_ISS" SortExpression="ACQ_ISS">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="RETANTION" HeaderText="RETANTION" SortExpression="RETANTION">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="POSTING_TYPE" HeaderText="POSTING_TYPE" SortExpression="POSTING_TYPE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="NETWORK_NAME" HeaderText="NETWORK_NAME" SortExpression="NETWORK_NAME">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="TXN_TYPE" HeaderText="TXN_TYPE" SortExpression="TXN_TYPE">
                                                                                            </asp:BoundField>  
                                                                                            <asp:TemplateField HeaderText="Delete">
                                                                                            <ItemTemplate>
                                                                                            <asp:LinkButton ID="lbldelete" runat="server" CausesValidation="False" OnClick="lbldelete_Click" CommandName="Delete" >Delete</asp:LinkButton>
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
            <asp:PostBackTrigger ControlID="Btnexport" />
         </Triggers>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfUpdateId" runat="server" />
    <asp:HiddenField ID="SrcIsSuccess" runat="server" />
    <asp:HiddenField ID="DesIsSuccess" runat="server" />

</asp:Content>
