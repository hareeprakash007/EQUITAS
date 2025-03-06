<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="BR_Branch_Configuration.aspx.cs" Inherits="StarRECON.BR_Branch_Configuration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {


            $("#<%= btnSaveInt.ClientID %>").click(function () {
                var Msg = '';
             
                var Count = 1;
                
                if ($("#<%= ddlFinancialId.ClientID %>").val() == "0" || $('#<%= ddlFinancialId.ClientID %>').val() == null) {
                    Msg = Msg + Count + '. Please select the Finantial' + '\n';
                    Count++;
                }

               
                else if ($("#<%= txtBIC.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Branch Code.' + '\n';
                    Count++;
                }
                else if ($("#<%= txtBranchName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Branch Name.' + '\n';
                    Count++;
                }
                else if ($("#<%= txtAddress.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Address.' + '\n';
                    Count++;
                }
                else if ($("#<%= txtContactNumber.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Contact Number.' + '\n';
                    Count++;
                }
                else if ($("#<%= txtAgentID.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Agent ID.' + '\n';
                    Count++;
                }
                else if ($("#<%= txtFlexCode.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Flex Code.' + '\n';
                    Count++;
                }

                else if ($("#<%= txtRomName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the ROM Name.' + '\n';
                    Count++;
                }
                else if ($("#<%= txtOpsRegion.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the OPS Region.' + '\n';
                    Count++;
                }
                else if ($("#<%= txtBRCity.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the City.' + '\n';
                    Count++;
                }
                else if ($("#<%= txtBRState.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the State.' + '\n';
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




//        function test(txtBIC) {
//            var BranchCode = $('#txtBIC').val();
//            debugger;
//            $.ajax({
//                type: 'POST',
//                datatype:'json',
//                url:  "BR_Branch_Configuration.aspx/CheckBranchCodeAvailability",
//                data: { branchCode: BranchCode },

//                success: function (data) {
//                if(data!="")
//                {
//                 var code=JSON.parse(data);
//                 $('#txtBIC').val(code[0].BIC);
//                 $('#txtBranchName').val(code[0].BRANCH_NAME);
//                 $('#txtAddress').val(code[0].ADDRESS);
//                 $('#txtContactNumber').val(code[0].CONTACT_NO);
//                 $('#txtAgentID').val(code[0].AGENT_ID);
//                 $('#txtFlexCode').val(code[0].FLEX_CODE);
//                 $('#txtRomName').val(code[0].ROM_NAME);
//                 $('#txtOpsRegion').val(code[0].OPS_REGION);
//                 $('#txtBRCity').val(code[0].BR_CITY);
//                 $('#txtBRState').val(code[0].BR_STATE);
//                }
//                    if(data== 0){

//                 $('#txtBIC').val('');
//                 $('#txtBranchName').val('');
//                 $('#txtAddress').val('');
//                 $('#txtContactNumber').val('');
//                 $('#txtAgentID').val('');
//                 $('#txtFlexCode').val('');
//                 $('#txtRomName').val('');
//                 $('#txtOpsRegion').val('');
//                 $('#txtBRCity').val('');
//                 $('#txtBRState').val('');
//                    }
//                },
//                //error: function (msg) {
//                //    alert(0); alert(msg);
//                //}
//            });
//        }



    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
         

         <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" Visible="false" runat="server" Text="alert" CssClass="lbl"
                            Height="30px" Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <%--<ajaxToolkit:ModalPopupExtender ID="ModalPopUpExtender" runat="server" TargetControlID="btnDummy"
                PopupControlID="pnlpopup" CancelControlID="btnCancel" BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>--%>
            <div align="center">

               <ajaxToolkit:TabContainer ID="ajaxTabContainer" runat="server" CssClass="fancy fancy-blue">
                                    <ajaxToolkit:TabPanel ID="TabPanel1" runat="server">
                                        <HeaderTemplate>
                                            ESFB BR Configuration
                                        </HeaderTemplate>
                                       <ContentTemplate>
                                            <asp:Panel ID="Panel1" Height="450px" Width="900px" runat="server">
                <table bgcolor="#ffffff" style="position: relative; width: 100%; height: 100%;" border="0"
                    cellpadding="0" cellspacing="0" align="center">
                    <tr>
                        <td>
                            <img alt="" height="25" src="Images/cureve_01.jpg" width="10" />
                        </td>
                        <td align="left" background="Images/cureve_03.jpg" width="100%">
                            <div class="subTitle">
                                Branch Configuration</div>
                        </td>
                        <td>
                            <img alt="" height="25" src="Images/cureve_05.jpg" width="14" />
                        </td>
                    </tr>
                    <tr>
                        <td background="Images/cureve_06.jpg" height="100%" valign="top">
                            <img alt="" height="1" src="Images/cureve_06.jpg" width="10" />
                        </td>
                        <td align="left" width="100%" valign="top" align="center">
                            <table style="height: 100%; width: 100%;">
                                <tr>
                                    <td style="overflow: auto; border: 1px solid #000001; background-color: #D6E4E1;
                                        height: 100%; width: 30%;">
                                        <table style="overflow: auto; height: 75%; width: 100%; border-style: none;">
                                            <tr id="trddlFin" runat="server">
                                                <td class="lbl">
                                                    Financial Name/Fin ID
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlFinancialId" TabIndex="2" CssClass="ddl" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged"
                                                        runat="server" Width="150px" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    BIC
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtBIC" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                        MaxLength="50"  onchange="test(this);"
                                                        Style="text-transform: uppercase" Width="150px"></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Branch Name
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtBranchName" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                         Style="text-transform: uppercase" TabIndex="3"
                                                        Width="150px"></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Address
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAddress" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                         Style="text-transform: uppercase" TabIndex="4"
                                                        Width="150px"></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Contact Number
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtContactNumber" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                         Style="text-transform: uppercase" TabIndex="5"
                                                        Width="150px"></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Agent ID
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAgentID" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                         Style="text-transform: uppercase" TabIndex="5"
                                                        Width="150px"></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Flex Code
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtFlexCode" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                         Style="text-transform: uppercase" TabIndex="5"
                                                        Width="150px"></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Rom Name
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtRomName" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                         Style="text-transform: uppercase" TabIndex="5"
                                                        Width="150px"></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    OPS Region
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtOpsRegion" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                         Style="text-transform: uppercase" TabIndex="5"
                                                        Width="150px"></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    BR City
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtBRCity" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                         Style="text-transform: uppercase" TabIndex="5"
                                                        Width="150px"></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    BR State
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtBRState" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                         Style="text-transform: uppercase" TabIndex="3"
                                                        Width="150px"></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td background="Images/cureve_08.jpg">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <img alt="" height="15" src="Images/cureve_11.jpg" width="10" />
                        </td>
                        <td background="Images/cureve_12.jpg">
                            <img height="15" src="Images/cureve_12.jpg" alt="" width="1" />
                        </td>
                        <td>
                            <img alt="" height="15" src="Images/cureve_14.jpg" width="14" />
                        </td>
                    </tr>
                    <tr>
                        <%-- OnClick="btnEdit_Click"
                    OnClick="btnSave_Click"
                    OnClick="btnDelete_Click" 
                     OnClick="btnCancel_Click"
                        --%>
                        <td colspan="3" align="center">
                            <asp:Button ID="btnNewInt" runat="Server" Text="New" CssClass="bluebtn" BackColor="transparent"
                                OnClick="btnNew_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                            <asp:Button ID="btnEditInt" runat="Server" Text="Edit" CssClass="bluebtn" BackColor="transparent"
                                 BorderStyle="None" OnClick="btnEdit_Click" BorderColor="transparent"></asp:Button>
                            <asp:Button ID="btnSaveInt" runat="Server" Text="Save" CssClass="bluebtn" BackColor="transparent"
                                OnClick="btnSave_Click" BorderStyle="None" runat="Server" BorderColor="transparent"></asp:Button>
                            <asp:Button ID="btnDeleteInt" OnClick="btnDelete_Click" runat="Server" Text="Delete" CssClass="redbtnbig" BackColor="transparent"
                                BorderStyle="None" BorderColor="transparent" Height="26px" Width="80px"></asp:Button>
                            <asp:Button ID="btnCancelInt" OnClick="btnCancel_Click" runat="server" Text="Cancel" CssClass="redbtnbig" BackColor="transparent"
                                BorderStyle="None" BorderColor="transparent" Height="26px" Width="80px"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="width: 90%;" colspan="4">
                            <div id="divTranIDGrid" runat="server" style="overflow: auto; height: 160px; width: 950px;
                                position: relative;">
                                <asp:GridView ID="gvBranchConfig" runat="server" Width="300px" AutoGenerateColumns="False"
                                    GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvBrConfig_SelectedIndexChanged" EmptyDataText="No Records Found">
                                    <%--OnRowDataBound="grvTranID_RowDataBound" --%>
                                    <%--OnSelectedIndexChanged="grvTranID_SelectedIndexChanged"--%>
                                    <Columns>
                                        <%-- <asp:BoundField DataField="SNo" SortExpression="SNo" Visible="true" HeaderText="ID">
                                        </asp:BoundField>--%>
                                       <%-- <asp:TemplateField HeaderText="Edit">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="btnEdit" runat="server" ToolTip="Click To Edit" AlternateText="Edit"
                                                    ImageUrl="~/Images/Edit.gif" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Delete">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="btnDelete" runat="server" OnClientClick="return window.confirm('Are you sure to delete this entity, this will cause lose of tables and its data')"
                                                    ToolTip="Click To Delete" AlternateText="Delete" ImageUrl="~/Images/Delete.gif"
                                                    CommandName="Delete" />
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:BoundField DataField="FIN_ID" SortExpression="FIN_ID" Visible="true" HeaderText="ID">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="BIC" SortExpression="BIC" HeaderText="BIC"></asp:BoundField>
                                        <asp:BoundField DataField="BRANCH_NAME" SortExpression="BRANCH_NAME" HeaderText="Branch Name">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="ADDRESS" SortExpression="ADDRESS" HeaderText="Address">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="CONTACT_NO" SortExpression="CONTACT_NO" HeaderText="Contact Number">
                                        </asp:BoundField>
                                        <%--<asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="STATUS">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>--%>
                                        <asp:BoundField DataField="AGENT_ID" SortExpression="AGENT_ID" HeaderText="Agent ID">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="FLEX_CODE" SortExpression="FLEX_CODE" HeaderText="Flex Code">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="ROM_NAME" SortExpression="ROM_NAME" HeaderText="Rom Name">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="OPS_REGION" SortExpression="OPS_REGION" HeaderText="OPS Region">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="BR_CITY" SortExpression="BR_CITY" HeaderText="BR City">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="BR_STATE" SortExpression="BR_STATE" HeaderText="BR State">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:CommandField ShowSelectButton="true" HeaderText="Select For Edit/Delete ">
                                            <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                            </ItemStyle>
                                        </asp:CommandField>
                                    </Columns>
                                    <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                                    <RowStyle CssClass="td" Wrap="True" />
                                    <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                    <FooterStyle CssClass="gridFooterRowStyle" Wrap="True" />
                                    <PagerStyle BackColor="#6B696B" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                </asp:GridView>
                            </div>
                        </td>
                    </tr>
                </table>
                        </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>


                                          <ajaxToolkit:TabPanel ID="TabPanel2" runat="server">
                                        <HeaderTemplate>
                                            NON-ESFB BR Configuration
                                        </HeaderTemplate>
                                       <ContentTemplate>
                                            <asp:Panel ID="Panel2" Height="450px" Width="900px" runat="server">
                <table bgcolor="#ffffff" style="position: relative; width: 100%; height: 100%;" border="0"
                    cellpadding="0" cellspacing="0" align="center">
                    <tr>
                        <td>
                            <img alt="" height="25" src="Images/cureve_01.jpg" width="10" />
                        </td>
                        <td align="left" background="Images/cureve_03.jpg" width="100%">
                            <div class="subTitle">
                                Branch Configuration</div>
                        </td>
                        <td>
                            <img alt="" height="25" src="Images/cureve_05.jpg" width="14" />
                        </td>
                    </tr>
                    <tr>
                        <td background="Images/cureve_06.jpg" height="100%" valign="top">
                            <img alt="" height="1" src="Images/cureve_06.jpg" width="10" />
                        </td>
                        <td align="left" width="100%" valign="top" align="center">
                            <table style="height: 100%; width: 100%;">
                                <tr>
                                    <td style="overflow: auto; border: 1px solid #000001; background-color: #D6E4E1;
                                        height: 100%; width: 30%;">
                                        <table style="overflow: auto; height: 75%; width: 100%; border-style: none;">
                                            <tr id="tr1" runat="server">
                                                <td class="lbl">
                                                    Financial Name/Fin ID
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlfin" TabIndex="2" CssClass="ddl" OnSelectedIndexChanged="ddlfin_SelectedIndexChanged"
                                                        runat="server" Width="150px" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Deposit Branch Id
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtdpbrid" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                        MaxLength="50"  onchange="test(this);"
                                                        Style="text-transform: uppercase" Width="150px"></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Collection Branch Id
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtclbrid" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                         Style="text-transform: uppercase" TabIndex="3"
                                                        Width="150px"></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                           
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td background="Images/cureve_08.jpg">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <img alt="" height="15" src="Images/cureve_11.jpg" width="10" />
                        </td>
                        <td background="Images/cureve_12.jpg">
                            <img height="15" src="Images/cureve_12.jpg" alt="" width="1" />
                        </td>
                        <td>
                            <img alt="" height="15" src="Images/cureve_14.jpg" width="14" />
                        </td>
                    </tr>
                    <tr>
                        <%-- OnClick="btnEdit_Click"
                    OnClick="btnSave_Click"
                    OnClick="btnDelete_Click" 
                     OnClick="btnCancel_Click"
                        --%>
                        <td colspan="3" align="center">
                            <asp:Button ID="btnnew2" runat="Server" Text="New" CssClass="bluebtn" BackColor="transparent"
                                OnClick="btnnew2_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                            <asp:Button ID="btnedit2" runat="Server" Text="Edit" CssClass="bluebtn" BackColor="transparent"
                                 BorderStyle="None" OnClick="btnedit2_Click" BorderColor="transparent"></asp:Button>
                            <asp:Button ID="btnsave2" runat="Server" Text="Save" CssClass="bluebtn" BackColor="transparent"
                                OnClick="btnsave2_Click" BorderStyle="None" runat="Server" BorderColor="transparent"></asp:Button>
                            <asp:Button ID="btndelete2" OnClick="btndelete2_Click" runat="Server" Text="Delete" CssClass="redbtnbig" BackColor="transparent"
                                BorderStyle="None" BorderColor="transparent" Height="26px" Width="80px"></asp:Button>
                            <asp:Button ID="btncancel2" OnClick="btncancel2_Click" runat="server" Text="Cancel" CssClass="redbtnbig" BackColor="transparent"
                                BorderStyle="None" BorderColor="transparent" Height="26px" Width="80px"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="width: 90%;" colspan="4">
                            <div id="div1" runat="server" style="overflow: auto; height: 160px; width: 950px;
                                position: relative;">
                                <asp:GridView ID="grvnonesfb" runat="server" Width="300px" AutoGenerateColumns="False"
                                    GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvnonesfb_SelectedIndexChanged" EmptyDataText="No Records Found">
                                    
                                    <Columns>

                                        <asp:BoundField DataField="SNO" SortExpression="SNO" Visible="true" HeaderText="SNO">
                                        </asp:BoundField>
                                   
                                        <asp:BoundField DataField="BANK_NAME" SortExpression="BANK_NAME" Visible="true" HeaderText="BANK_NAME">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="BRANCH_CODE" SortExpression="DEPOSIT_CODE" HeaderText="DEPOSIT CODE"></asp:BoundField>
                                        <asp:BoundField DataField="COLL_BRANCH_CODE" SortExpression="COLLECTION_ID" HeaderText="COLLECTION ID">
                                        </asp:BoundField>
                                 
                                     
 
                                        <asp:CommandField ShowSelectButton="true" HeaderText="Select For Edit/Delete ">
                                            <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                            </ItemStyle>
                                        </asp:CommandField>
                                    </Columns>
                                    <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                                    <RowStyle CssClass="td" Wrap="True" />
                                    <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                    <FooterStyle CssClass="gridFooterRowStyle" Wrap="True" />
                                    <PagerStyle BackColor="#6B696B" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                </asp:GridView>
                            </div>
                        </td>
                    </tr>
                </table>
                        </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                      </ajaxToolkit:TabContainer>
            </div>
            <%--  <div id="Div2" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblEntityVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="901px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>--%>
            <asp:HiddenField ID="hdnsno" runat="server" />
        </ContentTemplate>
        
    </asp:UpdatePanel>
</asp:Content>
