<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BR_Search.aspx.cs" Inherits="StarRECON.BR_Search" MasterPageFile="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript"  language="javascript">


        function pageLoad() {

            $("#<%= txtReceiptNo.ClientID %>").attr('maxlength', '50');
            $("#<%= txtTxnSequenceNo.ClientID %>").attr('maxlength', '50');
            $("#<%= txtLoanAccountNo.ClientID %>").attr('maxlength', '50');
            $("#<%= txtPayInSlipNo.ClientID %>").attr('maxlength', '50');
            $("#<%= txtChequeNo.ClientID %>").attr('maxlength', '50');
            $("#<%= txtLoanNo.ClientID %>").attr('maxlength', '50');


            $(document).ready(function () {
                $("#<%= btnDownload.ClientID %>").click(function () {
                    if ($("#<%= ddlDownloadRpt.ClientID %>").val() == null || $("#<%= ddlDownloadRpt.ClientID %>").val() == "") {

                        alert('Select Report Download option.');
                        event.preventDefault();
                        return;
                    }



                });
            });

        }

        function BtnSearchfn() {
            var Msg = '';
            var Count = 1;

            if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                if ($("#<%= txtReceiptNo.ClientID %>").val() == "") {
                    if ($("#<%= txtTxnSequenceNo.ClientID %>").val() == "") {
                        if ($("#<%= txtLoanAccountNo.ClientID %>").val() == "") {
                            if ($("#<%= txtPayInSlipNo.ClientID %>").val() == "") {
                                if ($("#<%= txtChequeNo.ClientID %>").val() == "") {
                                    if ($("#<%= txtLoanNo.ClientID %>").val() == "") {
                                        Msg = Msg + Count + '. Please Enter Atleast One Field...' + '\n';
                                        Count++;
                                    }
                                }
                            }
                        }

                    }
                }
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else {
                return true;
            }

            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else {
                return true;
            }
        }


        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
            //            $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
            return false;
        }



        
          </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr align="center">
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Search BR
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;"
                            border="0">
                            <tr>
                                <td align="center">
                                    <table style="width: 100%; height: 90%;" border="0" cellpadding="0" cellspacing="0"
                                        bgcolor="#FFFFFF">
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
                                            <td align="center" valign="middle">
                                                <table border="0" cellpadding="3" cellspacing="10" align="center" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td >
                                                                <asp:Label ID="lblFinName" runat="server" Text="Financial Name" CssClass="lbl" />
                                                            </td>
                                                            <td  >
                                                                <asp:DropDownList ID="ddlFinName" runat="server" Width="155px" CssClass="ddl" ToolTip="Financial Name"
                                                                    AutoPostBack="True">
                                                                    <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                             <td>
                                                                <asp:Label ID="lblChequeNo" runat="server" ToolTip="Cheque Number" Text="Cheque Number"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                             <td>
                                                                <asp:TextBox ID="txtChequeNo" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="UTR/Cheque No" MaxLength="300"></asp:TextBox><font style="color: Red;
                                                                        font-weight: bold; font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblReceiptNo" runat="server" ToolTip="Receipt Number" Text="Receipt Number"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtReceiptNo" runat="server" CssClass="txt"  ToolTip="Receipt Number"
                                                                    AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"></asp:TextBox>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                           
                                                             <td>
                                                                <asp:Label ID="Label1" runat="server" ToolTip="Loan Number" Text="Loan Number"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                             <td>
                                                                <asp:TextBox ID="txtLoanNo" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Loan Number" MaxLength="300"></asp:TextBox><font style="color: Red;
                                                                        font-weight: bold; font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                           
                                                        </tr>
                                                        <tr>
   
                                                            <td>
                                                                <asp:Label ID="lblPaySlipInNo" runat="server" ToolTip="UTR/PayIn Slip Number" Text="UTR/PayIn Slip Number"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtPayInSlipNo" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Pay Slip No" MaxLength="300"></asp:TextBox><font style="color: Red;
                                                                        font-weight: bold; font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                              <td>
                                                                <asp:Label ID="lblTxnSequenceNo" runat="server" ToolTip="Transaction Sequence Number"
                                                                    Text="Transaction Sequence Number" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTxnSequenceNo" runat="server" CssClass="txt" AutoCompleteType="Disabled"
                                                                    onfocus="disableautocompletion(this.id);" ToolTip="Transaction Sequence Number"
                                                                    MaxLength="30"></asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px;
                                                                        font-family: Verdana;"> * </font>
                                                            </td> 
                                                             <td>
                                                                <asp:Label ID="lblLoanAccountNo" runat="server" ToolTip="Loan Account Number" Text="Loan Account Number"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtLoanAccountNo" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Loan Account Number" MaxLength="300"></asp:TextBox><font
                                                                        style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                    </font>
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
                            <tr style="height: 25px;">
                                <td colspan="8" valign="top">
                                    <div style="left: 50px; position: relative; top: 1px; width: 90%;" align="center">
                                        <asp:Button ID="btnSearch" runat="Server" Text="Search" CssClass="bluebtn" BackColor="Transparent"
                                            OnClick="btnSearch_Click" BorderColor="Transparent" BorderStyle="None" OnClientClick="return BtnSearchfn();">
                                        </asp:Button>
                                        <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                            CssClass="redbtnbig" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                            Height="26px" Width="80px"></asp:Button>
                                    </div>
                                </td>
                            </tr>
                          <tr></tr>
                              <tr style="height: 25px;">
                             
                             <td>
                                    <asp:DropDownList ID="ddlDownloadRpt" runat="server" Width="120px" Height="25px" CssClass="ddlDropDownSmall"  
                                        ToolTip="Export Report " >
                                    </asp:DropDownList>
                               
                                     <asp:Button ID="btnDownload" runat="Server" Text="Download " CssClass="bluebtn" BackColor="Transparent"
                                        OnClick="btnDownload_Click"   BorderColor="Transparent" BorderStyle="None" >
                                        </asp:Button>
                                      <%--  OnClick="btnDownload_Click"--%>
                                </td>
                                </tr>
                                 <tr></tr>
                            <tr >
                                <td align="center" >
                                    
                                    <div id="div2" style="overflow-x: scroll; position: relative; left: 5px; width: 100%;
                                        height: 300px; text-align: left;">
                                        <asp:GridView ID="GridBRSearch" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                            CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found">
                                            <HeaderStyle Wrap="false" />
                                            <Columns>
                                                <asp:BoundField DataField="IDENTIFICATION" SortExpression="IDENTIFICATION" HeaderText="IDENTIFICATION" NullDisplayText="-">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL NAME" NullDisplayText="-">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="amount_source" SortExpression="amount_source" HeaderText="AMOUNT" NullDisplayText="-">
                                                </asp:BoundField>                                              
                                                <asp:BoundField DataField="TXN_SEQ_NO" SortExpression="TXN_SEQ_NO" HeaderText="TRANSACTION SEQUENCE NO" NullDisplayText="-">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="RECEIPT_NO" SortExpression="RECEIPT_NO" HeaderText="RECEIPT NO" NullDisplayText="-">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AC_NUM1" SortExpression="AC_NUM1" HeaderText="LOAN ACCOUNT NO" NullDisplayText="-">
                                                </asp:BoundField>
                                                 <asp:BoundField DataField="PAN" SortExpression="PAN" HeaderText="CHEQUE NO" NullDisplayText="-">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REFNUM_3" SortExpression="REFNUM_3" HeaderText="UTR/PAYIN SLIP NO" NullDisplayText="-" >
                                                </asp:BoundField>
                                                <asp:BoundField DataField="LOAN_NO" SortExpression="LOAN_NO" HeaderText="LOAN NO" NullDisplayText="-" >
                                                </asp:BoundField>
                  
                                                <asp:BoundField DataField="txn_date" SortExpression="txn_date" HeaderText="TRANSACTION DATE"
                                                    DataFormatString="{0:dd/MM/yyyy}" NullDisplayText="-"></asp:BoundField>
                                                     <asp:BoundField DataField="Status" SortExpression="Status" HeaderText="TRANSACTION STATUS" NullDisplayText="-" >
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
                    </td>
                </tr>
            </table>
           
        </ContentTemplate>
 <Triggers>
            <asp:PostBackTrigger ControlID="btnDownload"></asp:PostBackTrigger>
                  </Triggers>
    </asp:UpdatePanel>
</asp:Content>