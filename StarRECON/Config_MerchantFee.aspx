<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Config_MerchantFee.aspx.cs"
    Inherits="StarRecon.Config_MerchantFee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function pageLoad() {
            
                $("#<%= txtDate.ClientID %>").unbind();
                $("#<%= txtDate.ClientID %>").datepicker();
                $("#<%= txtDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            
        }
        function Validate() {
            //alert('a');
            var Msg = '';
            var Count = 1;
            /*
            if (!$('#<%=rblFeeConfig.ClientID %>').is("checked")) {
            Msg = Msg + Count + '.Select Type of Configuration...!' + '\n';
            Count++;
            }*/
            if ($('#<%=rblPOSPurchase.ClientID%>').prop('checked') == false && $('#<%=rblCommision.ClientID%>').prop('checked') == false && $('#<%=rblEncashment.ClientID%>').prop('checked') == false && $('#<%=rblSwitchFees.ClientID%>').prop('checked') == false) {
                Msg = Msg + Count + '.Select fees option...!' + '\n';
                Count++;
            }
            if ($('#<%=libMerchant.ClientID%>').val() == "--Select--") {
                Msg = Msg + Count + '.Select Entity Name...!' + '\n';
                Count++;
            }
            if ($('#<%=txtAcquirer.ClientID%>').val() == "0") {
                Msg = Msg + Count + '.Enter Acquirer Amount..!' + '\n';
                Count++;
            }
            if ($('#<%=txtIssuer.ClientID%>').val() == "0") {
                Msg = Msg + Count + '.Enter Issuer Amount...!' + '\n';
                Count++;
            }
            if ($('#<%=txtTax.ClientID%>').val() == "") {
                Msg = Msg + Count + '.Enter Tax Amount...!' + '\n';
                Count++;
            }
            if ($('#<%=txtDate.ClientID%>').val() == "") {
                Msg = Msg + Count + '.Select Date...!' + '\n';
                Count++;
            }
            if ($('#<%=ddlBCUR.ClientID%>').val() == "0") {
                Msg = Msg + Count + '.Select Acquirer currency ...!' + '\n';
                Count++;
            }
            if ($('#<%=ddlBISS.ClientID%>').val() == "0") {
                Msg = Msg + Count + '.Select Issuer currency ...!' + '\n';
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
   <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <contenttemplate>
           <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Merchant Fee
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
                                    <table style="height: 100%; width: 100%;">
                                        <tr>
                                            <td style="width: 50%;" align="center">
                                                <div style="width: 100%; height: 50%;">
                                                    <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" style="width: 100%">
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
                                                                <div id="Div1" style="position: relative; width:600PX;" runat="server" align="left">
                                                                   
                                                                    <table style="width:20%;">
                                                                        <tr>
                                                                            <td style="background-color: #ce181e; width:20%;">
                                                                                <center>
                                                                                    <asp:Label ID="lblFName" runat="server" CssClass="lbl" Font-Bold="True" 
                                                                                        Font-Underline="False" ForeColor="ActiveCaptionText" Text="Financial Name"></asp:Label>
                                                                                </center>
                                                                            </td>
                                                                            <td style="background-color: #ce181e; width:5%;">
                                                                                <table width="60%">
                                                                                    <tr>
                                                                                        <td style="width:30%;">
                                                                                            <asp:RadioButton ID="rblFeeConfig" runat="server" AutoPostBack="True" 
                                                                                                CssClass="rbl" Font-Bold="True" Font-Size="8pt" ForeColor="buttonface" 
                                                                                                 Text="Fee Configuration" Checked="true" 
                                                                                                ToolTip="Fee Configuration" />
                                                                                        </td>
                                                                                       
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td valign="top">
                                                                                <table>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="ddlFinName" runat="server" AutoPostBack="True"  OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged"
                                                                                                CssClass="ddl" ToolTip="Financial Name">  
                                                                                                
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <div style="background-color: #ce181e;">
                                                                                                <center>
                                                                                                    <asp:Label ID="lblMerchant" runat="server" CssClass="lbl" Font-Bold="True" Width="170px" 
                                                                                                        Font-Underline="False" ForeColor="ActiveCaptionText" Text="Merchant Name"></asp:Label>
                                                                                                </center>
                                                                                            </div>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <div style="width: 150px; overflow: auto">
                                                                                                <asp:ListBox ID="libMerchant" runat="server" AutoPostBack="True" CssClass="ddl" 
                                                                                                     ToolTip="Entity Name" OnSelectedIndexChanged="libMerchant_SelectedIndexChanged" Height="140px" Width="135px"></asp:ListBox>
                                                                                            </div>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                            <td valign="top">
                                                                                <table style="width:100%;">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <div ID="FeeConfig" runat="server" 
                                                                                                style="left: 291px; width: 680px; top: 204px; height: 155px; background-color: #EDEDED">
                                                                                                <table width="100%">
                                                                                                    <tr style="height: 30px; background-color: #ce181e;">
                                                                                                        <td>
                                                                                                            <asp:RadioButton ID="rblPOSPurchase" runat="server" AutoPostBack="True" 
                                                                                                                CssClass="rbl" Font-Bold="True" ForeColor="White" GroupName="C" 
                                                                                                                OnCheckedChanged="rblPOSPurchase_CheckedChanged" Text="Pos Purchase" 
                                                                                                                ToolTip="Balance Enquiry Fees" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:RadioButton ID="rblCommision" runat="server" AutoPostBack="True" 
                                                                                                                CssClass="rbl" Font-Bold="True" ForeColor="White" GroupName="C" 
                                                                                                                OnCheckedChanged="rblCommision_CheckedChanged" Text="Commision" 
                                                                                                                ToolTip="ATM Cash withdrawal" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:RadioButton ID="rblEncashment" runat="server" AutoPostBack="True" CssClass="rbl" 
                                                                                                                Font-Bold="True" ForeColor="White" GroupName="C" 
                                                                                                                OnCheckedChanged="rblEncashment_CheckedChanged" Text="Encashment" 
                                                                                                                ToolTip="POS Purchase" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:RadioButton ID="rblSwitchFees" runat="server" AutoPostBack="True" 
                                                                                                                CssClass="rbl" Font-Bold="True" ForeColor="White" GroupName="C" 
                                                                                                                OnCheckedChanged="rblSwitchFees_CheckedChanged" Text="Switching Fees" 
                                                                                                                ToolTip="Switching Fees" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr style="height: 30px;">
                                                                                                    
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblBalabceEnquiry" runat="server" CssClass="lbl" 
                                                                                                                Font-Underline="True" Text="Balance Enquiry Fees"></asp:Label>
                                                                                                        </td>
                                                                                                        
                                                                                                        <td>
                                                                                                            <table width="100%">
                                                                                                                <tr>
                                                                                                                    <td style="width: 50%">
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblFeeRange"  runat="server" Visible="false" CssClass="lbl" ForeColor="Black" 
                                                                                                                            Text="Range"></asp:Label>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                            </table>
                                                                                                        </td>
                                                                                                        <td colspan="2">
                                                                                                            <asp:DropDownList ID="ddlFeeRange" runat="server" AutoPostBack="True" 
                                                                                                                CssClass="ddl" Font-Bold="True" Visible="false" ToolTip="List of Range" Width="100px">
                                                                                                                <asp:ListItem Text="GENERAL" Value="1"></asp:ListItem>
                                                                                                                <asp:ListItem Text="RANGE1" Value="2"></asp:ListItem>
                                                                                                                <asp:ListItem Text="RANGE2" Value="3"></asp:ListItem>
                                                                                                                <asp:ListItem Text="RANGE3" Value="4"></asp:ListItem>
                                                                                                            </asp:DropDownList>
                                                                                                        </td>
                                                                                                         
                                                                                                    </tr>
                                                                                                    <tr style="height: 30%;">
                                                                                                        <td colspan="4">
                                                                                                            <table width="100%">
                                                                                                                <tr>
                                                                                                                    <td style="width:3%;">
                                                                                                                        <asp:Label ID="lblDate" CssClass="lbl" runat="server" Text="Date of Fee"></asp:Label>
                                                                                                                     </td>
                                                                                                         
                                                                                                                    <td style="width:3%;">
                                                                                                                        <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" Width="100px" CssClass="txt"  runat="server"></asp:TextBox>
                                                                                                                    </td>
                                                                                                                    <td style="width:3%;" >
                                                                                                                        <asp:Label ID="lblTax" runat="server" CssClass="lbl" Text="Tax"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td style="width:3%;">
                                                                                                                        <asp:TextBox ID="txtTax" AutoCompleteType="Disabled" runat="server" CssClass="txt" MaxLength="8" 
                                                                                                                            ReadOnly="True" Width="50px" onkeypress="return isNumeric(this,event);" ToolTip="Tax"></asp:TextBox>
                                                                                                                    </td>
                                                                                                                    <td style="width:3%;" >
                                                                                                                        <asp:Label ID="lblBAcquirer" runat="server" CssClass="lbl" Text="Acquirer"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td style="width:3%;">
                                                                                                                        <asp:TextBox ID="txtAcquirer" AutoCompleteType="Disabled" runat="server" CssClass="txt" MaxLength="8" 
                                                                                                                            ReadOnly="True" Width="50px" onkeypress="return isNumeric(this,event);" ToolTip="Acquirer Fee Amount">0</asp:TextBox>
                                                                                                                    </td>
                                                                                                                    <td style="width:3%;">
                                                                                                                    <asp:DropDownList ID="ddlBCUR" Width="50px" runat="server" CssClass="ddl"></asp:DropDownList>
                                                                                                                        
                                                                                                                    </td>
                                                                                                                    <td style="width:3%;">
                                                                                                                        <asp:Label ID="lblBIssuer" runat="server" CssClass="lbl" Text="Issuer"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td style="width:3%;">
                                                                                                                        <asp:TextBox ID="txtIssuer" AutoCompleteType="Disabled"  runat="server" CssClass="txt" MaxLength="8" 
                                                                                                                            ReadOnly="True" Width="50px" onkeypress="return isNumeric(this,event);" ToolTip="Issuer Fee Amount">0</asp:TextBox>
                                                                                                                    </td>
                                                                                                                    <td style="width:3%;">
                                                                                                                       <asp:DropDownList ID="ddlBISS" Width="50px" runat="server" CssClass="ddl"></asp:DropDownList>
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
                                                                                                                      <asp:Label ID="lblFinID" runat="server" Text="Financial ID" Width="70px" CssClass="lbl"></asp:Label>
                                                                                                                  </td>
                                                                                                                  <td>
                                                                                                                      <asp:TextBox ID="txtFinID" runat="server" Width="150px" CssClass="txt" ReadOnly="true"
                                                                                                                          ToolTip="Financial ID"></asp:TextBox>
                                                                                                                      <asp:HiddenField ID="HReason" runat="server" />
                                                                                                                      <asp:HiddenField ID="HRemarks" runat="server" />
                                                                                                                  </td>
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
                                                                                            </div>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr><td colspan="4" style="height:50%;">
                                                                                                    <div style="position: relative; overflow: auto; width:690px;">
                                                                                                    <asp:GridView ID="grvFeeConfig" EmptyDataText="No Records Found" runat="server" 
                                                                                                            CssClass="mGrid" GridLines="Vertical"
                                                                                                        CellPadding="5" AutoGenerateColumns="False"
                                                                                                            OnSelectedIndexChanged="grvFeeConfig_SelectedIndexChanged" OnRowDataBound="grvFeeConfig_RowDataBound"  
                                                                                                            onrowcreated="grvFeeConfig_RowCreated">
                                                                                                    <Columns>
                                                                                                        <asp:BoundField DataField="FEE_CONFIG_TYPE" HeaderText="FEECONFIG_TYPE">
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
                                                                                                        <asp:BoundField DataField="FEE_DATE" HeaderText="FEEDATE">
                                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                                        </asp:BoundField>
                                                                                                        <asp:BoundField DataField="SERVICE_TAX" HeaderText="SERVICETAX">
                                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                                        </asp:BoundField>
                                                                                                        <asp:BoundField DataField="ACQ_AMT" HeaderText="ACQAMT">
                                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                                        </asp:BoundField>
                                                                                                        <asp:BoundField DataField="ISS_AMT" HeaderText="ISSAMT">
                                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                                        </asp:BoundField>
                                                                                                        <asp:BoundField DataField="CUR_CODE" HeaderText="CURCODE">
                                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                                        </asp:BoundField>
                                                                                                        <asp:BoundField DataField="FEE_TYPE" HeaderText="FEETYPE">
                                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                                        </asp:BoundField>
                                                                                                        <asp:BoundField DataField="SERVICE_TAX" HeaderText="SERVICETAX">
                                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                                        </asp:BoundField>
                                                                                                        <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO">
                                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                                        </asp:BoundField>
                                                                                                        <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                                        </asp:BoundField>
                                                                                                        <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="Maker User">
                                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                                        </asp:BoundField>
                                                                                                        <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID"
                                                                                                            HeaderText="Checker User">
                                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                                        </asp:BoundField>
                                                                                                        <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="Created Date">
                                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                                        </asp:BoundField>
                                                                                                        <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Authorized/Rejected Date">
                                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                                        </asp:BoundField>
                                                                                                        <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="Reject Reason">
                                                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                                                        </asp:BoundField>
                                                                                                        <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="Remarks">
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
                                                                                                    
                                                                                                    </div></td></tr>
                                                                                </table>
                                                                            </td>
                                                                            
                                                                                                   
                                                                                                    
                                                                        </tr>
                                                                    </table>
                                                                    </div>
                                                                    </td>
                                                            <td background="Images/cureve_08.jpg">
                                                            </td>
                                                                        </tr>
                                                                       
                                                        <tr>
                                                                        <td style="width: 11px">
                                                                            <img alt="" height="15" src="Images/cureve_11.jpg" width="10"> </img></td>
                                                                        <td background="Images/cureve_12.jpg">
                                                                            <img height="15" src="Images/cureve_12.jpg" width="1"> </img></td>
                                                                        <td>
                                                                            <img alt="" height="15" src="Images/cureve_14.jpg" width="14"> </img></td>
                                                        </tr>
                                                    </table>
                                                 </div>
                                             </td>
                                             </tr>
                                             <tr>
                                                            <td align="center">
                                                                <asp:Button ID="btnEdit" runat="server" BackColor="Transparent" 
                                                                    BorderColor="Transparent" BorderStyle="None" CssClass="bluebtn" 
                                                                    OnClick="btnEdit_Click" Text="Edit" ToolTip="Edit" />
                                                                <asp:Button ID="btnSave" runat="server" BackColor="Transparent" 
                                                                    BorderColor="Transparent" BorderStyle="None" CssClass="bluebtn" 
                                                                    OnClick="btnSave_Click" OnClientClick="return Validate()" Text="Save" 
                                                                    ToolTip="Save" />
                                                                <asp:Button ID="btnCancel" runat="server" BackColor="Transparent" 
                                                                    BorderColor="Transparent" BorderStyle="None" CssClass="redbtnbig" 
                                                                    OnClick="btnCancel_Click" Text="Cancel" ToolTip="Cancel" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                            </td>
                                        </tr>
                        </table>
                        </td>
                        </tr>
                        </table>
                       <div id="Div2" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblMerchantFeeVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="461px" Font-Bold="True" Font-Size="13pt"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </contenttemplate>
    </asp:UpdatePanel>
</asp:Content>
