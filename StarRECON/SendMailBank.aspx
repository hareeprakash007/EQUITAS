<%@ Page Title="StarRECON" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="SendMailBank.aspx.cs" Inherits="StarRECON.SendMailBank" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function Search_Gridview(strKey) {
            var strGV = '<%= gvBankMailConfig.ClientID %>'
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
    <script type="text/javascript" language="javascript">

        function pageLoad() {
            $("#<%=gvBankMailConfig.ClientID%> input[id*='cb_All']:checkbox").click(function () {
                var cbAll_checked = $(this).prop("checked");
                $("#<%=gvBankMailConfig.ClientID%> input[id*='cb_ind']:checkbox").prop('checked', cbAll_checked);
            });


            $("#<%= txtfiledate.ClientID %>").unbind();
            $("#<%= txtfiledate.ClientID %>").datepicker();
            $("#<%= txtfiledate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= btnFetch.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
//                if ($("#<%= txtfiledate.ClientID %>").val() == "")  {
//                    Msg = Msg + Count + '. Please Select the Date.' + '\n';
//                    Count++;
//                }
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

        
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" Visible="false" Text="Note: ToMail & CCMail Use More Than One Mail ID,Please Give Comma(,) Seperator" runat="server" CssClass="lbl"
                            Height="30px" Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="RED"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Send Mail to Banks
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;"
                            border="0">
                            <tr>
                                <td align="center">
                                    <table style="width: 40%; height: 100%;" border="0" cellpadding="0" cellspacing="0"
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
                                  <table>
                                     <tbody>

                                         <tr id="trddlFin" runat="server">

                                              <td style="width: 50%; padding-left: 25px;">
                                                            <asp:Label ID="Label1" runat="server" Text="Financial Name" CssClass="lbl"></asp:Label>
                                                  </td>
                                                  <td>
                                                               <asp:DropDownList ID="ddlFinancialId" TabIndex="2" CssClass="ddl" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged"
                                                                   runat="server" Width="156px" AutoPostBack="true">
                                                               </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                 * </font>
                                                  </td>
                                                  </tr>
                                                    <tr>
                                                      <td style="width: 50%; padding-left: 25px;">
                                                                                <asp:Label ID="Label2" runat="server" Text="Transaction Type" CssClass="lbl"></asp:Label>
                                                         </td>
                                                     <td style="width: 60%;">
                                                         <%-- <asp:DropDownList ID="ddltxn_type" OnSelectedIndexChanged="ddltxn_type_SelectedIndexChanged"
                                                              runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                <asp:ListItem Text="DISPUTE" Value="D"></asp:ListItem>
                                                                <asp:ListItem Text="ATM-POS" Value="AP"></asp:ListItem>--%>
                                                                <asp:DropDownList ID="ddltxn_type" OnSelectedIndexChanged="ddltxn_type_SelectedIndexChanged"
                                              runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                          
                                                          </asp:DropDownList>
                                                          <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                              * </font>
                                                      </td>
                                                    </tr>
                                                   <tr>
                                      <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label8" runat="server" Text="Report Name" CssClass="lbl"></asp:Label>
                                       </td>
                                     <td style="width: 60%;">
                                          <asp:DropDownList ID="ddlReportName" OnSelectedIndexChanged="ddlReportName_SelectedIndexChanged"
                                              runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                              <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                          </asp:DropDownList>
                                          <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                              * </font>
                                      </td>
                                      </tr>
                                                                                           <%--<tr>
                                                      <td style="width: 50%; padding-left: 25px;">
                                                                                <asp:Label ID="Label11" runat="server" Text="Bank Name" CssClass="lbl"></asp:Label>
                                                         </td>
                                                     <td style="width: 60%;">
                                                          <asp:DropDownList ID="ddlbankname" OnSelectedIndexChanged="ddlbankname_SelectedIndexChanged"
                                                              runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                                <asp:ListItem Text="---All---" Value="0"></asp:ListItem>
                                                          </asp:DropDownList>
                                                          <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                              * </font>
                                                      </td>
                                                    </tr>--%>
                                            <tr>

                                        <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label9" runat="server" Text="Subject" CssClass="lbl"></asp:Label>
                                         </td>
                                        <td>
                                            <asp:TextBox ID="txtSubject" runat="server" Style= AutoCompleteType="Disabled"
                                            ToolTip="Remarks"  onfocus="disableautocompletion(this.id);"
                                            MaxLength="300" width="200px" TextMode="MultiLine" ></asp:TextBox><font style="color: Red; font-weight: bold;
                                                font-size: 11px; font-family: Verdana;"> * </font>
<%--                                            <asp:TextBox ID="txtSubject" runat="server" AutoCompleteType="Disabled" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                Style="text-transform: uppercase" TabIndex="3" Width="150px"></asp:TextBox>
                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                * </font>--%>
                                        </td>
                                    </tr>
                                    <tr>

                                        <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label10" runat="server" Text="Mail Body" CssClass="lbl"></asp:Label>
                                         </td>
                                        <td>
                                           <asp:TextBox ID="txtbody" runat="server" Style= AutoCompleteType="Disabled"
                                            ToolTip="Remarks"  onfocus="disableautocompletion(this.id);"
                                            MaxLength="300" width="200px" TextMode="MultiLine" ></asp:TextBox><font style="color: Red; font-weight: bold;
                                                font-size: 11px; font-family: Verdana;"> * </font>
                                          <%--  <asp:TextBox ID="txtbody" runat="server" AutoCompleteType="Disabled" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                Style="text-transform: uppercase" TabIndex="3" Width="150px"></asp:TextBox>
                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                * </font>--%>
                                        </td>
                                    </tr>
                                    <%-- <asp:ImageButton id="imagebutton1" runat="server" AlternateText="ImageButton 1" ImageAlign="left" Height="20px" ToolTip="Update"  Width="20px" ImageUrl="~/Images/Update.png"
                         OnClick="ImageButton_Click"/> --%>     
                                    <tr>

                                        <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label4" runat="server" Text="To Mail Address" CssClass="lbl"></asp:Label>
                                         </td>
                                        <td>
                                      <asp:TextBox ID="txtToMailAddress" runat="server" Style="text-transform: uppercase;" AutoCompleteType="Disabled"
                                            ToolTip="Remarks" onclick="ValidateEmail(this)" onfocus="disableautocompletion(this.id);"
                                            MaxLength="300" width="200px" TextMode="MultiLine" ></asp:TextBox><font style="color: Red; font-weight: bold;
                                                font-size: 11px; font-family: Verdana;"> * </font>
                                                <asp:HiddenField ID="HiddenField1" runat="server" />
                                                 <asp:RegularExpressionValidator ID="valRegExEmail" runat="server" ControlToValidate="txtToMailAddress"
                                                Display="None" ErrorMessage="Please give a valid email address" ValidationGroup="StaffAddValidation" ValidationExpression="^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z\.][a-zA-Z]{1,3}$"></asp:RegularExpressionValidator> 
                                        </td>
                                    </tr>
                                    <tr>

                                        <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label5" runat="server" Text="CC Mail Address" CssClass="lbl"></asp:Label>
                                         </td>
                                        <td>
                                              <asp:TextBox ID="txtCCMailAddress" runat="server" Style="text-transform: uppercase;" AutoCompleteType="Disabled"
                                            ToolTip="Remarks" onclick="ValidateEmail(this)" onfocus="disableautocompletion(this.id);" 
                                            MaxLength="300" width="200px" TextMode="MultiLine" ></asp:TextBox>
                                             <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtCCMailAddress"
                                                 Display="None" ErrorMessage="Please give a valid email address" ValidationGroup="StaffAddValidation" ValidationExpression="^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z\.][a-zA-Z]{1,3}$"></asp:RegularExpressionValidator> 
                                            <font style="color: Red; font-weight: bold;
                                                font-size: 11px; font-family: Verdana;"> * </font>
                                              <%--  <asp:HiddenField ID="HiddenField2" runat="server" />--%>
                                                
                                        </td>
                                    </tr>
                                                                        <tr>

                                        <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label7" runat="server" Text="Mail Path" CssClass="lbl"></asp:Label>
                                         </td>
                                        <td>
                                              <asp:TextBox ID="txtMailpath" runat="server" Style="text-transform: uppercase;" AutoCompleteType="Disabled"
                                            ToolTip="Remarks" onclick="ValidateEmail(this)" onfocus="disableautocompletion(this.id);" 
                                            MaxLength="300" width="200px" TextMode="MultiLine" ></asp:TextBox>
                                             <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtMailpath"
                                                 Display="None"  ValidationGroup="StaffAddValidation"></asp:RegularExpressionValidator> 
                                            <font style="color: Red; font-weight: bold;
                                                font-size: 11px; font-family: Verdana;"> * </font>
                                              <%--  <asp:HiddenField ID="HiddenField2" runat="server" />--%>
                                                
                                        </td>
                                    </tr>
                                                        <tr>
                                                            <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label6" runat="server" Text="Settlement Value" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFsettlementvalue" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" CssClass="txt" ToolTip="Settlement"></asp:TextBox><font
                                                                    style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label3" runat="server" Text="Date" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtfiledate" runat="server" CssClass="txt" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" ToolTip="Date"></asp:TextBox><font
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
                                       <tr ID="tdProgress" style="display: none;">
              
                <td colspan="3">
                    <img src="Images/HorizandalProgress.gif" alt="Progress" />
                </td>
                                       <tr>
              
                <td colspan="3" align="center">
                 
               
                    <asp:Button ID="btnFetch" runat="Server" Text="Fetch" CssClass="bluebtn" BackColor="transparent"
                        OnClick="btnFetch_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                         <asp:Button ID="btnSendMail" runat="Server" Text="Send Mail" CssClass="bluebtn" BackColor="transparent"
                        OnClick="btnSendMail_Click" BorderStyle="None" BorderColor="transparent"></asp:Button> 
<%--                          <asp:Button ID="BtnUpdate" runat="Server" Text="Update" CssClass="bluebtn" BackColor="transparent"
                        OnClick="btnUpdate_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>    --%>      
                           
<%--                                       <td>
                                       <EditItemTemplate>
                                        <asp:ImageButton ID="btnUpdate" CommandName="Update" runat="server" ImageUrl="~/Images/Update.png"
                                            ToolTip="Update" Height="20px" Width="20px" />
                                    </EditItemTemplate>
                                    </td>         --%>          
                </td>
                                    </table>
                                </td>
                            </tr>

                            <tr>
                                <td align="center">

                                    <div id="gvReportConfig" style="overflow: auto; position: relative; width: 800px; height: 200px;
                                        text-align: left;">
                                        <asp:GridView ID="gvBankMailConfig" runat="server" Width="800px" AutoGenerateColumns="False"
                                            GridLines="Vertical" CellPadding="1" CssClass="mGrid" OnSelectedIndexChanged="gvBankMailConfig_SelectedIndexChanged"
                                            EmptyDataText="No Records Found" OnRowDataBound="gvBankMailConfig_RowDataBound" OnRowCommand="gvBankMailConfig_RowCommand">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                             <asp:CheckBox ID="cb_ind" runat="server"/>
                                                      </ItemTemplate>
                                                      <HeaderTemplate>
                                                           <asp:CheckBox ID="cb_All" runat="server"/>
                                                     </HeaderTemplate>
                                                 </asp:TemplateField>
                                          <asp:BoundField DataField="FILE_NAME" SortExpression="FILE_NAME" HeaderText="FILE_NAME">
                                       </asp:BoundField>
                                   <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Button ID="btnDownload" Text="Download" runat="server" CommandName="Download"
                                        CommandArgument="<%# Container.DataItemIndex %>" />
                                </ItemTemplate>
                            </asp:TemplateField>
<%--                                           <asp:TemplateField>
                                               <ItemTemplate>
                                            <asp:LinkButton ID="lnkDownload" Text="Download" CommandArgument='<%# Eval("FILE_NAME") %>' runat="server" OnClick="DownloadFile"></asp:LinkButton>
                                             </ItemTemplate>
                                           </asp:TemplateField>--%>
                                 <%--   <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Button ID="btnDownload" Text="Download" runat="server" CommandName="Download"   runat="server" OnClick="DownloadFile"
                                        CommandArgument="<%# Container.DataItemIndex %>" CausesValidation="false" />
                                </ItemTemplate>
                            </asp:TemplateField>--%>

                                            </Columns>
                                             <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>

        </ContentTemplate>
          <Triggers>
            <asp:PostBackTrigger ControlID="gvBankMailConfig"></asp:PostBackTrigger>
            <%--       <asp:AsyncPostBackTrigger ControlID="btnFilter" EventName="btnFilter_Click" />--%>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
