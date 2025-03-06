<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Config_DomesticFee.aspx.cs" Inherits="StarRECON.Config_DomesticFee" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
 <script type="text/javascript">
     function pageLoad() {
         $("#<%= txtDate.ClientID %>").unbind();
         $("#<%= txtDate.ClientID %>").datepicker();
         $("#<%= txtDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
     }

     function Validate() {
         var Msg = '';
         var Count = 1;

         if ($('#<%=ddlFinName.ClientID%>').val() == "0") {
             Msg = Msg + Count + '.Select Financial Name...!' + '\n';
             Count++;
         }
         if ($('#<%=ddlTxnType.ClientID%>').val() == "0") {
             Msg = Msg + Count + '.Select Transcation  Type...!' + '\n';
             Count++;
         } 
         if ($('#<%=libEntity.ClientID%>').val() == "0") {
             Msg = Msg + Count + '.Select Entity Name...!' + '\n';
             Count++;
         }
         if ($('#<%=txtDate.ClientID%>').val() == "") {
             Msg = Msg + Count + '.Select Date...!' + '\n';
             Count++;
         }
         if ($('#<%=txtAcquirer.ClientID%>').val() == "0") {
             Msg = Msg + Count + '.Select Acquirer Amount...!' + '\n';
             Count++;
         }
         if ($('#<%=txtIssuer.ClientID%>').val() == "0") {
             Msg = Msg + Count + '.Select Issuer Amount...!' + '\n';
             Count++;
         }
         if ($('#<%=txtAcquirer.ClientID%>').val() > 0 && $('#<%=ddlACQCUR.ClientID%>').val() == "0") {
             Msg = Msg + Count + '.Select Acquirer currency ...!' + '\n';
             Count++;
         }
         if ($('#<%=txtIssuer.ClientID%>').val() > 0 && $('#<%=ddlISSCUR.ClientID%>').val() == "0") {
             Msg = Msg + Count + '.Select Issuer currency ...!' + '\n';
             Count++;
         }


         if ($('#<%=ACQTax.ClientID%>').val() == "") {
             document.getElementById($('#<%=ACQTax.ClientID%>').val(0));
         }
         if ($('#<%=txtAcqSwitchingFee.ClientID%>').val() == "") {
             document.getElementById($('#<%=txtAcqSwitchingFee.ClientID%>').val(0));
         }
         if ($('#<%=txtAcqSwitchingFeeTax.ClientID%>').val() == "") {
             document.getElementById($('#<%=txtAcqSwitchingFeeTax.ClientID%>').val(0));
         }

         if ($('#<%=txtIssuerSwitchingFee.ClientID%>').val() == "") {
             document.getElementById($('#<%=txtIssuerSwitchingFee.ClientID%>').val(0));
         }

         if ($('#<%=txtIssuerSwitchingFeeTax.ClientID%>').val() == "") {
             document.getElementById($('#<%=txtIssuerSwitchingFeeTax.ClientID%>').val(0));
         }

         if ($('#<%=IssTax.ClientID%>').val() == "") {
             document.getElementById($('#<%=IssTax.ClientID%>').val(0));

         }

         if (Msg != '') {
             alert(Msg);
             return false;
         }
         else
             return true;
     }

     function disableautocompletion(id) {
         var catchControl = document.getElementById(id);
         catchControl.setAttribute("autocomplete", "off");
     }
    
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <%--<table cellpadding="0" cellspacing="0" border="0" align="center" width="1000px">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblDomesticFeeVal" runat="server" Text="" CssClass="lblAlert"></asp:Label>
                    </td>
                </tr>
            </table>--%>
            <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Domestic Fee
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
                                    <table style="height: 100%; width:900px;" border='0'>
                                        <tr>
                                            <td style="width: 50%;" align="center">
                                                <div style="width:1000px; height: 50%;">
                                                    <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                        <tr>
                                                            <td style="width: 11px">
                                                                <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                            </td>
                                                            <td background="Images/cureve_03.jpg" align="left">
                                                            </td>
                                                            <td>
                                                                <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="100%" background="Images/cureve_06.jpg" valign="top" style="width: 11px">
                                                                <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                            </td>
                                                            <td align="left" valign="middle">
                                                                <table border="2" cellpadding="0" cellspacing="0" align="center">
                                                                    <tr>
                                                                        <td style="background-color: #32779b; width: 20%;">
                                                                            <center>
                                                                                <asp:Label ID="lblFName" runat="server" CssClass="lbl" Font-Bold="True" Font-Underline="False"
                                                                                    ForeColor="ActiveCaptionText" Text="Financial Name"></asp:Label>
                                                                            </center>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlFinName" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged"
                                                                                CssClass="ddl" ToolTip="Financial Name">
                                                                            </asp:DropDownList>
                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                * </font>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top">
                                                                            <table>
                                                                                <tr>
                                                                                    <td>
                                                                                        <div style="background-color: #32779b;">
                                                                                            <center>
                                                                                                <asp:Label ID="lblEntity" runat="server" CssClass="lbl" Font-Bold="True" Width="220px"
                                                                                                    Font-Underline="False" ForeColor="ActiveCaptionText" Text="Entity Name"></asp:Label>
                                                                                            </center>
                                                                                        </div>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <div style="width: 220px; overflow: auto">
                                                                                            <asp:ListBox ID="libEntity" runat="server" AutoPostBack="True" CssClass="ddl" ToolTip="Entity Name"
                                                                                                OnSelectedIndexChanged="libEntity_SelectedIndexChanged" Height="140px" Width="215px">
                                                                                            </asp:ListBox>
                                                                                        </div>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <table id="tbldetails" runat="server" style="width: 100%;" border="0" cellpadding="0" cellspacing="0" align="center">
                                                                                <tr>
                                                                                    <td>
                                                                                        <table width="100%" border="0" cellpadding="5" cellspacing="5" align="center">
                                                                                            <tr>
                                                                                                <td style="width: 3%;" colspan="1" align="center">
                                                                                                    <asp:Label ID="lblTransactionType" CssClass="lbl" runat="server" Text="Transaction Type"></asp:Label>
                                                                                                    <asp:DropDownList ID="ddlTxnType" runat="server" AutoPostBack="True" CssClass="ddl"
                                                                                                        ToolTip="Transaction Type" OnSelectedIndexChanged="ddlTxnType_OnSelectedIndexChanged">
                                                                                                    </asp:DropDownList>
                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                        * </font>
                                                                                                </td>
                                                                                                <td style="width: 3%;" align="center" colspan="1">
                                                                                                    <asp:Label ID="lblDate" CssClass="lbl" runat="server" Text="Date of Fee"></asp:Label>
                                                                                                    <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                        Width="100px" CssClass="txt" runat="server"></asp:TextBox>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 30%;">
                                                                                                <td colspan="4">
                                                                                                    <table width="100%" border="0" cellpadding="5" cellspacing="5" align="center">
                                                                                                        <tr>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:Label ID="lblBAcquirer" runat="server" CssClass="lbl" Text="Acquirer Fee"></asp:Label>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:TextBox ID="txtAcquirer" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    runat="server" CssClass="txt" MaxLength="8" Width="50px" onkeypress="return isFloatNumeric(this,event);"
                                                                                                                    ToolTip="Acquirer Fee Amount">0</asp:TextBox>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:Label ID="lblTax" runat="server" CssClass="lbl" Text="Acquirer Tax"></asp:Label>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:TextBox ID="ACQTax" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    runat="server" CssClass="txt" MaxLength="8" Width="50px" onkeypress="return isFloatNumeric(this,event);"
                                                                                                                    ToolTip="Tax">0</asp:TextBox>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:Label ID="lblAcqSwitchingFee" runat="server" CssClass="lbl" Text="Acquirer Switching Fee"></asp:Label>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:TextBox ID="txtAcqSwitchingFee" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    runat="server" CssClass="txt" MaxLength="8" Width="50px" onkeypress="return isFloatNumeric(this,event);"
                                                                                                                    ToolTip="IssTax">0</asp:TextBox>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:Label ID="lblAcqSwitchingFeeTax" runat="server" CssClass="lbl" Text="Acquirer Switching Fee Tax"></asp:Label>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:TextBox ID="txtAcqSwitchingFeeTax" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    runat="server" CssClass="txt" MaxLength="8" Width="50px" onkeypress="return isFloatNumeric(this,event);"
                                                                                                                    ToolTip="IssTax">0</asp:TextBox>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:Label ID="lblacqcur" runat="server" CssClass="lbl" Text="Acquirer Currency"></asp:Label>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:DropDownList ID="ddlACQCUR" Width="50px" AutoPostBack="true" runat="server"
                                                                                                                    CssClass="ddl">
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:Label ID="lblBIssuer" runat="server" CssClass="lbl" Text="Issuer Fee"></asp:Label>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:TextBox ID="txtIssuer" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    runat="server" CssClass="txt" MaxLength="8" Width="50px" onkeypress="return isFloatNumeric(this,event);"
                                                                                                                    ToolTip="Issuer Fee Amount">0</asp:TextBox>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:Label ID="lblIsstax" runat="server" CssClass="lbl" Text="Issuer Tax"></asp:Label>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:TextBox ID="IssTax" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    runat="server" CssClass="txt" MaxLength="8" Width="50px" onkeypress="return isFloatNumeric(this,event);"
                                                                                                                    ToolTip="IssTax">0</asp:TextBox>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:Label ID="lblIssuerSwitchFee" runat="server" CssClass="lbl" Text="Issuer Switching Fee"></asp:Label>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:TextBox ID="txtIssuerSwitchingFee" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    runat="server" CssClass="txt" MaxLength="8" Width="50px" onkeypress="return isFloatNumeric(this,event);"
                                                                                                                    ToolTip="IssTax">0</asp:TextBox>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:Label ID="lblIssuerSwitchFeeTax" runat="server" CssClass="lbl" Text="Issuer Switching Fee Tax"></asp:Label>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:TextBox ID="txtIssuerSwitchingFeeTax" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    runat="server" CssClass="txt" MaxLength="8" Width="50px" onkeypress="return isFloatNumeric(this,event);"
                                                                                                                    ToolTip="IssTax">0</asp:TextBox>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:Label ID="lblisscur" runat="server" CssClass="lbl" Text="Issuer Currency"></asp:Label>
                                                                                                            </td>
                                                                                                            <td style="width: 3%;">
                                                                                                                <asp:DropDownList ID="ddlISSCUR" Width="50px" AutoPostBack="true" runat="server"
                                                                                                                    CssClass="ddl">
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 30%;">
                                                                                                <td colspan="4">
                                                                                                    <table width="100%">
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:Label ID="lblReason" runat="server" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl" Width="156px">
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:Label ID="lblRemarks" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtRemarks" runat="server" Style="text-transform: uppercase;" autocomplete="off"
                                                                                                                    CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                                                                    MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <div style="position:relative; overflow: auto; width:960px; height:100px; border: 0px solid blue;">
                                                                                <asp:GridView ID="grvFeeConfig" EmptyDataText="No Records Found" runat="server" CssClass="mGrid"
                                                                                    GridLines="Vertical" CellPadding="2" width="962px" AutoGenerateColumns="False" OnSelectedIndexChanged="grvFeeConfig_SelectedIndexChanged"
                                                                                   >
                                                                                    <Columns>
                                                                                        <asp:BoundField DataField="FEE_CONFIG_TYPE" HeaderText="FEE_CONFIG_TYPE">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="FIN_ID" HeaderText="FIN_NAME">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="ENTITY_ID" HeaderText="ENTITYID">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="TXN_TYPE" HeaderText="TXNTYPE">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="ACQ_AMT" HeaderText="ACQAMT">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="ISS_AMT" HeaderText="ISSAMT">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="CUR_CODEACC" HeaderText="ACQCURCODE">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="CUR_CODEISS" HeaderText="ISSCURCODE">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="FEE_DATE" HeaderText="FEEDATE">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="FEE_TYPE" HeaderText="FEETYPE">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="SERVICE_TAXACC" HeaderText="ACQSERVICETAX">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="SERVICE_TAXISS" HeaderText="ISSSERVICETAX">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="ACQSwitchingFee"  HeaderText="ACQSWTFEE">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="ISSSwitchingFee"  HeaderText="ISSSWTFEE">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="ACQSwitchingFeeTax"  HeaderText="ACQSWTFEETAX">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="ISSSwitchingFeeTax"  HeaderText="ISSSWTFEETAX">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="DELETE_STATUS" SortExpression="DELETE_STATUS" HeaderText="DELETE_STATUS">
                                                                                        <ItemStyle Wrap="true"></ItemStyle>
                                                                                        </asp:BoundField>
                                                                                        <asp:CommandField ShowSelectButton="true" HeaderText="Select For Edit/Delete ">
                                                                                            <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                                                            </ItemStyle>
                                                                                        </asp:CommandField>
                                                                                    </Columns>
                                                                                    <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="true" />
                                                                                    <RowStyle CssClass="gridRowStyle" Wrap="true" />
                                                                                    <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="true" />
                                                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                    <RowStyle CssClass="td" Wrap="true" />
                                                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                                    <FooterStyle CssClass="gridFooterRowStyle" Wrap="true" />
                                                                                    <PagerStyle BackColor="#6B696B" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                                                                </asp:GridView>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                                <%--      </div>--%>
                                                            </td>
                                                            <td background="Images/cureve_08.jpg">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 11px">
                                                                <img alt="" height="15" src="Images/cureve_11.jpg" width="10"> </img>
                                                            </td>
                                                            <td background="Images/cureve_12.jpg">
                                                                <img height="15" src="Images/cureve_12.jpg" width="1"> </img>
                                                            </td>
                                                            <td>
                                                                <img alt="" height="15" src="Images/cureve_14.jpg" width="14"> </img>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:Button ID="btnEdit" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn" OnClick="btnEdit_Click" Text="Edit" ToolTip="Edit" />
                                                <asp:Button ID="btnSave" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn" OnClick="btnSave_Click" OnClientClick="return Validate()"
                                                    Text="Save" ToolTip="Save" />
                                                    <asp:Button ID="btnUpdate" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn" OnClick="btnUpdate_Click" OnClientClick="return Validate()"
                                                    Text="Update" ToolTip="Update" />
                                                <asp:Button ID="BtnDelete" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="redbtnbig" Text="Delete" ToolTip="Delete" Height="27px"
                                                    Width="65px" OnClick="BtnDelete_Click" />
                                                <%--<asp:Button ID="btnDeAuthorize" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="redbtnbig" Text="btnDeAuthorize" ToolTip="btnDeAuthorize" Height="27px"
                                                    Width="65px" OnClick="btnDeAuthorize_Click" />--%>
                                                <asp:Button ID="btnCancel" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="redbtnbig" OnClick="btnCancel_Click" Text="Cancel"
                                                    ToolTip="Cancel" Height="27px" Width="97px" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <div id="Div1" runat="server" style="position: absolute; top: 100px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <center>
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr align="center">
                    <td align="center">
                        <asp:Label ID="lblDomesticFeeVal" runat="server" Text=""  CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            </center>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
