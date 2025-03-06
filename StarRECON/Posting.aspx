<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master" CodeBehind="Posting.aspx.cs" Inherits="StarRECON.Posting" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
    function Search_Gridview1(strKey) {
        var strGV = '<%= Gridtxn.ClientID %>'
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

        $("#<%= btnxml.ClientID %>").click(function () {
            var Msg = '';
            var count = 1;
            if ($('#<%=ddlAdjtype.ClientID %>').val() == "0") {
                Msg = Msg + count + '.Select Adjustment type..!' + '\n';
                count++;
            }
            
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        });

        $("#<%= btngettxn.ClientID %>").click(function () {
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

            if ($('#<%=txtpostnum.ClientID%>').val().trim() == "") {
                Msg = Msg + count + '.Enter Posting   Number..!' + '\n';
                count++;
            }





            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        });

        function ConformFunction()
        {
        if (confirm("Are you sure you want to proceed?"))
            return true;
        else
            return false;
        }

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
<ContentTemplate>
 <table class="ContainerWrapper" style="height: 100%; width: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                  <tr class="ContainerHeader">
                    <td align="center">
                        Direct Posting Maker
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
                                                                                                AutoPostBack="True">
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                       
                                                                                         <td>
                                                                                            <asp:Label ID="lblFromdate" runat="server" Text="From Date" CssClass="lbl" ForeColor="Black"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtfromdate" runat="server" ToolTip="txtfromdate" CssClass="txt"
                                                                                                AutoCompleteType="Disabled">
                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="lblTodate" runat="server" Text="To Date" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="Txttodate" runat="server" ToolTip="Txttodate" CssClass="txt" AutoCompleteType="Disabled">
                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                  
                                                                                    <tr>
                                                                                     <td>
                                                                                            <asp:Label ID="Label2" runat="server" Text="Posting Number" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtpostnum" runat="server" ToolTip="txtinstno" CssClass="txt" AutoCompleteType="Disabled">
                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="lbldevicetye" runat="server" Text="Device Type" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="Dropdevicetype" runat="server" Width="155px" CssClass="ddl"
                                                                                                ToolTip="Device Type" OnSelectedIndexChanged="Dropdevicetype_SelectedIndexChanged"
                                                                                                AutoPostBack="true">
                                                                                                <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                                                <asp:ListItem Value="1" Text="ATM"></asp:ListItem>
                                                                                                <asp:ListItem Value="2" Text="FT"></asp:ListItem>
                                                                                                <asp:ListItem Value="3" Text="TBIRR"></asp:ListItem>
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="lblnetworkName" runat="server" Text="Network Name" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="Dropnetwork" runat="server" Width="155px" CssClass="ddl" ToolTip="Network Name"
                                                                                                OnSelectedIndexChanged="Dropnetwork_SelectedIndexChanged" AutoPostBack="true">
                                                                                                <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                                                <asp:ListItem Value="1" Text="BOA"></asp:ListItem>                                                        
                                                                                                <asp:ListItem Value="2" Text="ENS"></asp:ListItem>
                                                                                                <asp:ListItem Value="3" Text="TOPUP"></asp:ListItem>
                                                                                                <asp:ListItem Value="4" Text="GIZEPAY"></asp:ListItem>
                                                                                                <asp:ListItem Value="5" Text="BILLPY"></asp:ListItem>
                                                                                               
                                                                                                
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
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
                                                                            <asp:Button ID="Btnexport" Visible="false" runat="server"
                                                                                Text="EXCEL" CssClass="bluebtn" BackColor="Transparent" BorderColor="Transparent">
                                                                            </asp:Button>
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
                                                                        <td colspan="3" align="center">
                                                                            <asp:Button ID="btngettxn" OnClick="btngettxn_Click" runat="server" Text="Get Transaction"
                                                                                CssClass="bluebtn135" BackColor="Transparent" BorderColor="Transparent"></asp:Button>
                                                                                <asp:Button ID="btnGetPosting" OnClick="btnGetPosting_Click" runat="server" Text="Get Posted data"
                                                                                CssClass="bluebtn135" BackColor="Transparent" BorderColor="Transparent"></asp:Button>
                                                                        </td>
                                                                       
                                                                    </tr>
                                                                    <table>
                                                                        <tr>
                                                                            <td colspan="4" align="center">
                                                                                <asp:Label ID="Label4" CssClass="search" Font-Bold="true" Font-Size="Medium" ForeColor="Brown"
                                                                                    Text="Search" runat="server"></asp:Label>
                                                                                <asp:TextBox ID="TextBox1" runat="server" CssClass="search" onkeyup="Search_Gridview1(this)"></asp:TextBox><br />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>

                                                                            <td align="center">
                                                                                <div id="div2" style=" overflow-x: scroll; position: relative; left: 2PX; width:90%;
                                                                                    height: 300px; text-align: left;">
                                                                                    <asp:GridView ID="Gridtxn" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                                                                        CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found"
                                                                                        DataKeyNames="AC_NUM2">
                                                                                        <HeaderStyle Wrap="false"  />
                                                                                        
                                                                                      
                                                                                        <Columns>
                                                                                           <asp:TemplateField>
                                                                                            <ItemTemplate>                        
                                                                                              <asp:CheckBox runat="server" ID="rbView" AutoPostBack="true"/>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>
                                                                                             <asp:BoundField DataField="TXN_DATE" SortExpression="TXN_DATE" HeaderText="TXN_DATE">
                                                                                                </asp:BoundField>
                                                                                                 
                                                                                                <asp:BoundField DataField="NETWORK_NAME" SortExpression="NETWORK_NAME" HeaderText="NETWORK_NAME">
                                                                                                </asp:BoundField>
                                                                                                  <asp:BoundField DataField="DEBIT_CURRENCY" SortExpression="DEBIT_CURRENCY" HeaderText="CREDIT_CURRENCY">
                                                                                                </asp:BoundField>
                                                                                                 <asp:BoundField DataField="AC_NUM2" SortExpression="DB_ACCOUNT" HeaderText="CR_ACCOUNT">
                                                                                                </asp:BoundField>
                                                                 
                                                                                                <asp:BoundField DataField="AC_NUM1" SortExpression="CR_ACCOUNT" HeaderText="DB_ACCOUNT">
                                                                                                </asp:BoundField>
                                                                                                 <asp:BoundField DataField="CREDIT_AMOUNT" SortExpression="CREDIT_AMOUNT" HeaderText="AMOUNT_SOURCE">
                                                                                                </asp:BoundField>
                                                                                                 <asp:BoundField DataField="CREDIT_CURRENCY" SortExpression="CREDIT_CURRENCY" HeaderText="DEBIT_CURRENCY">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="PAN" SortExpression="PAN" HeaderText="PAN" ItemStyle-Width="10%">
                                                                                                </asp:BoundField>
                                                                                                  <asp:BoundField DataField="REFNUM" SortExpression="REFNUM" HeaderText="REFNUM">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="AUTH_CODE" SortExpression="AUTH_CODE" HeaderText="AUTH_CODE">
                                                                                                </asp:BoundField>
                                                                                                 <asp:BoundField DataField="TRACE_NO" SortExpression="TRACE_NO" HeaderText="TRACE_NO">
                                                                                                </asp:BoundField>
                                                                                                 <asp:BoundField DataField="ACQ_ISS_FLAG" SortExpression="ACQ_ISS_FLAG" HeaderText="ACQ_ISS_FLAG">
                                                                                                </asp:BoundField>
                                                                                                 <asp:BoundField DataField="TXN_UNIQUE_ID" SortExpression="TXN_UNIQUE_ID" HeaderText="TXN_UNIQUE_ID">
                                                                                                </asp:BoundField>
                                                                                                <asp:BoundField DataField="DEVICE_TYPE" SortExpression="DEVICE_TYPE" HeaderText="DEVICE_TYPE">
                                                                                                </asp:BoundField>
                                                                                                
                                                                                               
                                                                                               
                                                                                             
                                                                                        </Columns>
                                                                                        <FooterStyle Font-Bold="True" ForeColor="Teal" BackColor="DarkGray"></FooterStyle>
                                                                                        <RowStyle CssClass="td" Wrap="true" />
                                                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                                                    </asp:GridView>
                                                                                </div>
                                                                                  <td colspan="3" align="center">
                                                                            
                                                                        </td>
                                                                      
                                                                            </td>
                                                                        </tr>
                                                                         
                                                                    </table>
                                                                                    
                                                                                   
                                                                                            <asp:Label ID="lbladjtype" runat="server" Text="Adjustment type" CssClass="lbl"></asp:Label>
                                                                                        
                                                                                       
                                                                                            <asp:DropDownList ID="ddlAdjtype" runat="server" Width="155px" CssClass="ddl" ToolTip="Adjustment type"
                                                                                                 AutoPostBack="true">
                                                                                                <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                                                <asp:ListItem Value="1" Text="Single"></asp:ListItem>                                                        
                                                                                                <asp:ListItem Value="2" Text="Bulk Credit"></asp:ListItem>
                                                                                                <asp:ListItem Value="3" Text="Bulk Debit"></asp:ListItem>    
                                                                                                
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        
                                                                                        
                                                                     <asp:Button ID="btnxml" OnClick="btnxml_Click" runat="server" Text="Generate XML"
                                                                                CssClass="bluebtn135" BackColor="Transparent" BorderColor="Transparent" OnClientClick="if ( ! ConformFunction()) return false;"></asp:Button>
                                                                               
                                                                                    <div id="div3" style="overflow: auto; position: relative; left: 2PX; width: 920px;
                                                                                    height: 200px;top:10px">
                                                                                    <asp:GridView ID="grdPosting" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                                                                        CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found"  OnRowCommand="grdPosting_RowCommand">
                                                                                        <HeaderStyle Wrap="false" />
                                                                                        <Columns> 
                                                                                        <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                          
                                                                            <asp:ImageButton ID="imgDelete" CommandArgument='<%# Container.DataItemIndex %>'
                                                                                CommandName="DeleteKey" runat="server" ImageUrl="~/Images/Delete.gif" ToolTip="Delete"
                                                                                AlternateText="Delete" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                                        <asp:TemplateField HeaderText="Request File">
                                                                                            <ItemTemplate>
                                                                                              
                                                                                                    <asp:LinkButton runat="server" ID="lbDetail" OnClick="lnkdownload_Click" Text="Download File" data-ID='<%# Eval("POSTING_ID") %>' data-myData='<%# Eval("POSTING_FILENAME") %>' ></asp:LinkButton>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>                      
                                                                                             <asp:BoundField DataField="POSTING_ID" SortExpression="POSTING_ID" HeaderText="POSTING_ID">
                                                                                                </asp:BoundField>
                                                                                                  <asp:BoundField DataField="POSTING_FILENAME" SortExpression="POSTING_FILENAME" HeaderText="POSTING_FILENAME">
                                                                                                </asp:BoundField>
                                                                                                  <asp:BoundField DataField="DEBIT_ACC_NO" SortExpression="DEBIT_ACC_NO" HeaderText="DEBIT_ACC_NO">
                                                                                                </asp:BoundField>
                                                                                                  <asp:BoundField DataField="CREDIT_ACC" SortExpression="CREDIT_ACC" HeaderText="CREDIT_ACC">
                                                                                                </asp:BoundField>
                                                                                                  <asp:BoundField DataField="DEBIT_AMOUNT" SortExpression="DEBIT_AMOUNT" HeaderText="DEBIT_AMOUNT">
                                                                                                </asp:BoundField>
                                                                                                  <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="STATUS">
                                                                                                </asp:BoundField>
                                                                                                  <asp:BoundField DataField="CBS_RESPONSE" SortExpression="CBS_RESPONSE" HeaderText="CBS_RESPONSE">
                                                                                                </asp:BoundField>
                                                                                                 <asp:BoundField DataField="CBS_TXN_ID" SortExpression="CBS_TXN_ID" HeaderText="CBS_TXN_ID">
                                                                                                </asp:BoundField>
                                                                                                <asp:TemplateField HeaderText="Response File">
                                                                                            <ItemTemplate>
                                                                                              
                                                                                                    <asp:LinkButton runat="server" ID="lbResDetail" OnClick="lnkresdownload_Click" Text="Download File" data-ID='<%# Eval("POSTING_ID") %>' data-myData='<%# Eval("POSTING_FILENAME") %>' ></asp:LinkButton>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>  
                                                                                        </Columns>
                                                                                        <FooterStyle Font-Bold="True" ForeColor="Teal" BackColor="DarkGray"></FooterStyle>
                                                                                        <RowStyle CssClass="td" Wrap="true" />
                                                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                                                    </asp:GridView>
                                                                                </div>
                                                                    <tr>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
</table>
</div>
                                        </td>
                                        </tr>
                                        </table>
                </td>
                </tr>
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
                                <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </center>
            </div>
</ContentTemplate>
<Triggers>        
    <asp:PostBackTrigger ControlID="grdPosting" />
</Triggers>
</asp:UpdatePanel>
</asp:Content>
