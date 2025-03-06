<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ATMTicketDetails.aspx.cs" Inherits="StarRECON.ATMTicketDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript" language="javascript">
    function pageLoad() {

        $("#<%= txttxnFromSettleDate.ClientID %>").unbind();
        $("#<%= txttxnFromSettleDate.ClientID %>").datepicker();
        $("#<%= txttxnFromSettleDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
        $("#<%= txttxnToSettleDate.ClientID %>").unbind();
        $("#<%= txttxnToSettleDate.ClientID %>").datepicker();
        $("#<%= txttxnToSettleDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
        $("#<%= txtnetsettledate.ClientID %>").unbind();
        $("#<%= txtnetsettledate.ClientID %>").datepicker();
        $("#<%= txtnetsettledate.ClientID %>").keypress(function (event) { event.preventDefault(); });
        $("#<%= btnSave.ClientID %>").click(function () {
            var Msg = '';
            var Count = 1;
            if ($("#<%= ddlSelectNetworkType.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Please select the Network Name' + '\n';
                Count++;
            }          
            if ($("#<%= txttxnFromSettleDate.ClientID %>").val() == "From Date") {
                Msg = Msg + Count + '. Enter Pos txn From date.' + '\n';
                Count++;
            }
            if ($("#<%= txttxnToSettleDate.ClientID %>").val() == "To Date") {
                Msg = Msg + Count + '. Enter Pos txn To date.' + '\n';
                Count++;
            }            
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;

        });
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
         <div style="left: 5px; overflow: auto; position: relative;" id="divMain" >
            <table class="ContainerWrapper" style="height: 100%; overflow: auto;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0" >
                <tr class="ContainerHeader">
                    <td align="center">
                        Network Settlement Details
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
                                    <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" style="overflow: auto;">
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
                                            <td align="center" style="padding-left:10px;">
                                                <table>
                                                    <tbody>
                                                    
                        <tr style="padding-left:300px;" align="center">
                            <td align="center">
                                <asp:Label ID="lblSettlementVal" runat="server"  CssClass="lblAlert" ForeColor="Green"></asp:Label>
                            </td>
                        </tr>
                   
                                                        <tr>
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="lblFName" runat="server" Text="Financial Name" CssClass="lbl" />
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                                <asp:DropDownList ID="ddlFinName" runat="server" Width="150px" CssClass="ddl" ToolTip="Financial Name">
                                                                <asp:ListItem Value="0" Text="CBE"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                   
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="Label11" runat="server" Text="Device Type" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                                <asp:DropDownList ID="ddldevicetype" runat="server" Width="150px" CssClass="ddl" ToolTip="Device Type">
                                                                <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                                                                <asp:ListItem Value="1" Text="ATM"></asp:ListItem>
                                                                <asp:ListItem Value="2" Text="POS"></asp:ListItem>                                                              
                                                                </asp:DropDownList>
                                                                                   
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="lblSettlementStatementNetworkName" runat="server" Text="Network Name" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                                <asp:DropDownList ID="ddlSelectNetworkType" runat="server" Width="150px" CssClass="ddl" ToolTip="Network Type">
                                                                <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                                                                <asp:ListItem Value="1" Text="VISA"></asp:ListItem>
                                                                <asp:ListItem Value="2" Text="MASTER"></asp:ListItem>
                                                                <asp:ListItem Value="3" Text="CUP"></asp:ListItem> 
                                                                <asp:ListItem Value="4" Text="ENS"></asp:ListItem>                                                                
                                                                </asp:DropDownList>
                                                                                   
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="Label8" runat="server"  CssClass="lbl" Text="Network Settlement Date"></asp:Label>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                               <asp:TextBox ID ="txtnetsettledate" runat="server" Text="Date" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            </tr>                                                                                                          
                                                            <tr>
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="Label21" runat="server"  CssClass="lbl" Text="Txn  Date"></asp:Label>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                               <asp:TextBox ID ="txttxnFromSettleDate" runat="server" Text="From Date" CssClass="txt" Width="150px" ></asp:TextBox>
                                                               <asp:TextBox ID ="txttxnToSettleDate" runat="server" Text="To Date" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            </tr>
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="Label23" runat="server" CssClass="lbl" Text="Buying Exchange Rate"></asp:Label>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                               <asp:TextBox ID ="txtexchangerate" runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                        </tr> 
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="Label9" runat="server" CssClass="lbl" Text="Selling Exchange Rate"></asp:Label>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                               <asp:TextBox ID ="txtsellingexchangerate" runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                         <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="Label15" runat="server" CssClass="lbl" Text="Network Charge"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            <asp:TextBox ID ="txtCharge_Amount"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                      
                                                        </tr>
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="Label1" runat="server" Visible="false" CssClass="lbl" Text="Miscellaneous Charge"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            <asp:TextBox ID ="txtMiscellaneous_Charge"  Visible="false" runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                      
                                                        </tr>
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="Label4" runat="server" CssClass="lbl" Text="Reimbursement Fee"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            <asp:TextBox ID ="txtReimb_Fee"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                      
                                                        </tr> 
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="Label7" runat="server" CssClass="lbl" Text="Miscellaneous Income"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            <asp:TextBox ID ="txtMisce_Income"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                      
                                                        </tr>
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="Label10" runat="server" CssClass="lbl" Text="Rejected Count"></asp:Label>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                               <asp:TextBox ID ="txtrejetcedcount" runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="Label17" runat="server" CssClass="lbl" Text="Network Expense"></asp:Label>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                               <asp:TextBox ID ="txtnetexpense" runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="Label18" runat="server" CssClass="lbl" Text="Network Income"></asp:Label>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                               <asp:TextBox ID ="txtnetincome" runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                        </tr>                                                                                                                
                                                        <tr>                                                          
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="Label2" runat="server" CssClass="lbl" Text="Correspondent Acct"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtDCorres_Acct"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtCCorres_Acct"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                        
                                                        </tr>
                                                        <tr>                                                          
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="Label19" runat="server" CssClass="lbl" Text="DC SUSPENSE"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtdrdcsuspense"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtcrdcsuspense"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                        
                                                        </tr>
                                                        <tr>                                                          
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="Label20" runat="server" CssClass="lbl" Text="ADJ AND REF ON BRANCHES - Recv"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtdradjrecbranrec"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtcradjrecbranrec"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                        
                                                        </tr>
                                                        <tr>                                                          
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="Label22" runat="server" CssClass="lbl" Text="ADJ AND REF ON Network - Recv"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtdradjrefnetrec"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtcradjrefnetrec"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                        
                                                        </tr>
                                                        <tr>                                                          
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="Label24" runat="server" CssClass="lbl" Text="COURT CASE RECEIVABLE -Recv"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtdrcourt"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtcrcourt"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                        
                                                        </tr>
                                                        <tr>                                                          
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="Label25" runat="server" CssClass="lbl" Text="ADJ AND REF ON BRANCHES - Pay"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtdradjrecbranpay"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtcradjrecbranpay"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                        
                                                        </tr>
                                                        <tr>                                                          
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="Label27" runat="server" CssClass="lbl" Text="ADJ AND REF ON Network - Pay"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtdradjrecnetpay"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtcradjrecnetpay"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                        
                                                        </tr>
                                                        <tr>                                                          
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="Label28" runat="server" CssClass="lbl" Text="NATIONAL BANK OF ETHIOPIA"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtdrNBE"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtcrNBE"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                        
                                                        </tr>
                                                        <tr>                                                          
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="Label29" runat="server" CssClass="lbl" Text="ETH.SETTLMENT ACCT. ISSUING"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtdrethacciss"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtcrethacciss"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                        
                                                        </tr>
                                                        <tr>                                                          
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="Label30" runat="server" CssClass="lbl" Text="ETHIO PAY ACQUIRING"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtdrethpayacq"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtcrethpayacq"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                        
                                                        </tr>
                                                        <tr>                                                          
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="Label31" runat="server" CssClass="lbl" Text="ETHIO PAY ISSUING"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtdrethpayiss"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtcrethpayiss"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                        
                                                        </tr>
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="Label14" runat="server" CssClass="lbl" Text="Account Receivable"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtDR_Acct_Receiv"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtCR_Acct_Receiv"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                      
                                                        </tr>
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="Label3" runat="server" CssClass="lbl" Text="Account Payable"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtDR_Acct_Payable"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtCR_Acct_Payable"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                      
                                                        </tr>
                                                       
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="Label6" runat="server" CssClass="lbl" Text="Prepaid Card"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtDPrepaid_Account"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtCPrepaid_Account"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                       
                                                        </tr>
                                                        
                                                        <tr>
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="Label12" runat="server" CssClass="lbl" Text="Acquiring Settlement Account"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtDRAcq_Settle_Acc"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtCRAcq_Settle_Acc"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                      
                                                        </tr> 
                                                        <tr>                                                          
                                                             <td style="padding-left:15px;">
                                                                <asp:Label ID="Label5" runat="server" CssClass="lbl" Text="Issuing Settlement Account"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtDIss_Settle_Acc"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtCIss_Settle_Acc"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                     
                                                        </tr> 
                                                             <tr>                                                          
                                                             <td style="padding-left:15px;">
                                                                <asp:Label ID="Label13" runat="server" CssClass="lbl" Text="Market Exchange Profit"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtDmarket"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtCmarket"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                     
                                                        </tr>
                                                        <tr>                                                          
                                                             <td style="padding-left:15px;">
                                                                <asp:Label ID="Label16" runat="server" CssClass="lbl" Text="Adjustment And Refund"></asp:Label>
                                                            </td>                                                            
                                                            <td style="padding-left:10px;">
                                                            DR
                                                           <asp:TextBox ID ="txtDadjust"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                            CR
                                                           <asp:TextBox ID ="txtCadjust"  runat="server" text="0" CssClass="txt" Width="150px" ></asp:TextBox>
                                                            </td>                                                                                                                     
                                                        </tr>                                                                                                              
                                                        <tr>
                                                        <td colspan="3" align="center">
                                                        <asp:Button ID="btnSave" 
                                                            runat="Server" Text="Save" CssClass="bluebtn" OnClick="btnSave_Click" BackColor="Transparent" BorderStyle="None" 
                                                            BorderColor="Transparent"></asp:Button>
                                                        <asp:Button ID="btnCancel"  
                                                            runat="server" Text="Cancel" CssClass="redbtn" OnClick="btnCancel_Click" BackColor="Transparent" BorderStyle="None" 
                                                            BorderColor="Transparent"></asp:Button>
                                                        </td>
                                                            </tr>
                                          <tr>
                                <td>
                                </td>
                            </tr>
                                     <tr align="center" style="padding-left:50%">
                                      <td align="center">
                                            <asp:Label ID="Label26"  ForeColor="Brown" Font-Size="Medium" Font-Bold="true" Text="Search" runat="server" ></asp:Label>
                                           <asp:TextBox ID="Txtsearchfee" runat="server" Width="200px" Height="20px"   onkeyup="Search_Gridview(this)"></asp:TextBox>
                             </td>
                                   </tr>
                            <tr>
                                <td colspan="3" align="center">
                                    <div id="divid" style="overflow: auto; position: relative; width: 710px; height: 200px;
                                        text-align: left;">
                                        <asp:GridView ID="SettlementGrid" runat="server" Width="700px"
                                            AutoGenerateColumns="true" EmptyDataText="No Record Found" GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnRowCommand="SettlementGrid_RowCommand"  DataKeyNames="SNO">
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
                                                    </tbody>
                                                </table>
                                               
                                            </td>
                                            <td background="Images/cureve_08.jpg">
                                                &nbsp;
                                            </td>
                                        </tr>                                    
             
                                    </table>
                                </td>
                            </tr>
                            
                        </table>
                    </td>
                </tr>
                
            </table>      
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>s
</asp:Content>
