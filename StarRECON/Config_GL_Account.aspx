<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_GL_Account.aspx.cs" Inherits="StarRecon.Config_GL_Account" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
    function pageLoad() {


    }

    function BtnSavefn() {
        var Msg = '';
        var Count = 1;

        if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
            Msg = Msg + Count + '. Please select the Financial' + '\n';
            Count++;
        }
		 if ($('#<%=txtBankName.ClientID %>').val() == "") {
            Msg = Msg + Count + '. Please Enter the Bank_Name.' + '\n';
            Count++;
        }
        if ($('#<%=txtGLAccount.ClientID %>').val() == "") {
            Msg = Msg + Count + '. Please Enter the GL_Account.' + '\n';
            Count++;
        }

        if ($("#<%= txtStatementAccount.ClientID %>").val() == "") {
            Msg = Msg + Count + '. Please Enter the Statement Account' + '\n';
            Count++;
        }

        if ($("#<%= DropProductType.ClientID %>").val() == "0") {
            Msg = Msg + Count + '. Please select the Product Type' + '\n';
            Count++;
        }

        if ($("#<%= ddlrecontype.ClientID %>").val() == "0") {
            Msg = Msg + Count + '. Please select the recon Type' + '\n';
            Count++;
        }

        if ($("#<%= ddlreporttype.ClientID %>").val() == "0" && $('#ContentPlaceHolder1_ddlreporttype').is(':enabled')==true) {

         
            Msg = Msg + Count + '. Please select the Report Type' + '\n';
            Count++;
        }

        if (Msg != '') {
            alert(Msg);
            /*$('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');*/
            return false;
        }
        else
            return true;
    }
    </script>
    <script type="text/javascript">
        function Search_Gridview1(strKey) {
            var strGV = '<%= GridGLAccount.ClientID %>'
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
            <table class="ContainerWrapper" style="height: 100%; width: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        GL Account Page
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
                                                                        <td align="center" style="padding-left: 20px;">
                                                                            <table cellspacing="20" cellpadding="3" border="0" align="center">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="lblFinName" runat="server" Text="Financial Name" CssClass="lbl" />
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="ddlFinName" runat="server" Width="155px" CssClass="ddl" ToolTip="Financial Name"
                                                                                                AutoPostBack="True">
                                                                                                <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>

                                                                                        <td>
                                                                                            <asp:Label ID="ddlBankName" runat="server" Text="Bank Name" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtBankName" runat="server" ToolTip="BankName" CssClass="txt"
                                                                                                AutoCompleteType="Disabled">
                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>
                                                                                        </tr>
                                                                                        
                                                                                                                                                                              
                                                                                        <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="lblGLAccount" runat="server" Text="GL Account Number" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtGLAccount" runat="server" ToolTip="txtGLAccount" CssClass="txt"
                                                                                                AutoCompleteType="Disabled">
                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="lblStatementAccount" runat="server" Text="Statement Account" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtStatementAccount" runat="server" ToolTip="txtStatementAccount"
                                                                                                CssClass="txt" AutoCompleteType="Disabled">
                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>
                                                                                    </tr>

                                                                                      <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="lblProduct" runat="server" Text="Product Type" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <%--   OnSelectedIndexChanged="DropProductType_SelectedIndexChanged"--%>
                                                                                            <asp:DropDownList ID="DropProductType" runat="server" Width="155px" CssClass="ddl"
                                                                                                ToolTip="Device Type" AutoPostBack="true">
                                                                                                <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                                                <asp:ListItem Value="1" Text="RETAIL"></asp:ListItem>
                                                                                                <asp:ListItem Value="2" Text="VF"></asp:ListItem>
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>

                                                                                           <td>
                                                                                            <asp:Label ID="Label1" runat="server" Text="Recon Type" CssClass="lbl"></asp:Label>
                                                                                        </td>

                                                                                              <td>
                                                                                            <%--   OnSelectedIndexChanged="DropProductType_SelectedIndexChanged"--%>
                                                                                            <asp:DropDownList ID="ddlrecontype" runat="server" Width="155px" CssClass="ddl"
                                                                                                ToolTip="Device Type" AutoPostBack="true" OnSelectedIndexChanged="ddlrecontype_SelectedIndexChanged">
                               
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>
                                                                                    </tr>

                                                                                    <tr>
                                                                                                                                                                             <td>
                                                                                            <asp:Label ID="lblrpttype" runat="server" Text="Report Type" CssClass="lbl"></asp:Label>
                                                                                        </td>

                                                                                              <td>
                                                                                            <%--   OnSelectedIndexChanged="DropProductType_SelectedIndexChanged"--%>
                                                                                            <asp:DropDownList ID="ddlreporttype" runat="server" Width="155px" CssClass="ddl"
                                                                                                ToolTip="Device Type" AutoPostBack="true"> 
                                                                                                <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                                                <asp:ListItem Value="1" Text="COLLECTION"></asp:ListItem>
                                                                                                <asp:ListItem Value="2" Text="DISBURSEMENT"></asp:ListItem>
                                                                                            </asp:DropDownList>
                                                                                           <%-- <font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>--%>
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
                                                                            <asp:Button ID="Btnexport" Visible="false" runat="server" Text="EXCEL" CssClass="bluebtn"
                                                                                BackColor="Transparent" BorderColor="Transparent"></asp:Button>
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
                                                                    <tr style="height: 25px;">
                                                                        <%--   OnClick="btnSave_Click" OnClick="btnDecline_Click" --%>
                                                                        <td colspan="8" valign="top">
                                                                            <div style="left: 50px; position: relative; top: 1px; width: 90%;" align="center">

                                                                             <tr>
                                            <td colspan="3" align="center">
                                                <asp:Button ID="btnNewInt" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnEditInt" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnSaveInt" runat="Server" Text="Save" CssClass="bluebtn" BackColor="Transparent"
                                                                                    OnClick="btnSave_Click" BorderColor="Transparent" BorderStyle="None" OnClientClick="return BtnSavefn();">
                                                                                </asp:Button>
                                                <asp:Button ID="btnDeleteInt" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                    CssClass="redbtnbig" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                    Height="26px" Width="80px"></asp:Button>
                                                <asp:Button ID="btnCancelInt" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                    CssClass="redbtnbig" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                    Height="26px" Width="80px"></asp:Button>
                                            </td>
                                            </tr>

                                                                            
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                    <table>
                                                                        <tr>
                                                                            <td align="center">
                                                                                <div id="div2" style="overflow-x: scroll; position: relative; left: 2PX; width: 100%;
                                                                                    height: 300px; text-align: left;">
                                                                                    <asp:GridView ID="GridGLAccount" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                                                                        CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found" DataKeyNames="SNO"
                                                                                         OnRowDataBound="GridGLAccount_RowDataBound" OnSelectedIndexChanged="GridGLAccount_SelectedIndexChanged">
                                                                                        <HeaderStyle Wrap="false" />
                                                                                        <Columns>
                                                                                           
                                                                                            <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL NAME">
                                                                                            </asp:BoundField>
                                                                                             <asp:BoundField DataField="BANK_NAME" SortExpression="BANK_NAME" HeaderText="BANK NAME">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="STMT_EN_ACC" SortExpression="STMT_EN_ACC" HeaderText="STATEMENT ACCOUNT">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="GL_ACC" SortExpression="GL_ACC" HeaderText="GL ACCOUNT">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="PRODUCT_TYPE" SortExpression="PRODUCT_TYPE" HeaderText="PRODUCT TYPE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="CREATED DATE">
                                                                                            </asp:BoundField>
                                                                                              <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO" Visible="true">
                                                                                            </asp:BoundField>
                                                                                                <asp:BoundField DataField="RECON_TYPE" SortExpression="RECON_TYPE" HeaderText="RECON_TYPE">
                                                                                            </asp:BoundField>
                                                                                                <asp:BoundField DataField="REPORT_TYPE" SortExpression="REPORT_TYPE" HeaderText="REPORT_TYPE">
                                                                                            </asp:BoundField>
                                                                                            <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="Select For Edit/Delete"></asp:CommandField>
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
                                                </div>
                                    </table>
                                </td>
                            </tr>
                        </table>
                        </div>
                    </td>
                </tr>
            </table>
            </td> </tr> </table> </td> </tr> </table>
            <div id="Div1" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <center>
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr align="center">
                            <td align="center">
                                <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                            </td>
                            <asp:Label ID="lblEntitymapVal" runat="server" CssClass="lbl"></asp:Label>
                        </tr>
                    </table>
                </center>
            </div>
        </ContentTemplate>
        <%--<Triggers>        
    <asp:PostBackTrigger ControlID="grdPosting" />
</Triggers>--%>
    </asp:UpdatePanel>
</asp:Content>
