<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Gl_Add.aspx.cs" Inherits="StarRECON.Config_Gl_Add" %>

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
            if ($('#<%=txtGLName.ClientID %>').val() == "") {
                Msg = Msg + Count + '. Please Enter the GL_Name.' + '\n';
                Count++;
            }
            if ($('#<%=txtGLAccount.ClientID %>').val() == "") {
                Msg = Msg + Count + '. Please Enter the GL_Number.' + '\n';
                Count++;
            }

            if ($("#<%= txtGLClassification.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter the GL Classification' + '\n';
                Count++;
            }

            if ($("#<%= TxtBranch.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Please select the Branch' + '\n';
                Count++;
            }

            if ($("#<%= TxtIFSCCode.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Please select the IFSCCode' + '\n';
                Count++;
            }
            if ($("#<%= TxtState.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Please select the State' + '\n';
                Count++;
            }
            if ($("#<%= TxtDistrict.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Please select the District' + '\n';
                Count++;
            }
            if ($("#<%= TxtSolID.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Please select the SolId' + '\n';
                Count++;
            }
            if ($("#<%= TxtMICRCode.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Please select the MICR Code' + '\n';
                Count++;
            }

            if ($("#<%= ddlEODZero.ClientID %>").val() == "0" && $('#ContentPlaceHolder1_ddlEODZero').is(':enabled') == true) {


                Msg = Msg + Count + '. Please select the Eod Zero' + '\n';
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
            function Search_Gridview(strKey) {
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
                        GL Add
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
                                                                                            <asp:Label ID="ddlGLName" runat="server" Text="GL Name" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtGLName" runat="server" ToolTip="GLName" CssClass="txt" AutoCompleteType="Disabled">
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
                                                                                            <asp:Label ID="lblGLClassification" runat="server" Text="GL Classification" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtGLClassification" runat="server" ToolTip="txtGLClassification"
                                                                                                CssClass="txt" AutoCompleteType="Disabled">
                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="Label2" runat="server" Text="Department" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtDepartment" runat="server" ToolTip="Department" CssClass="txt"
                                                                                                AutoCompleteType="Disabled">
                                                                                            </asp:TextBox>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="Label3" runat="server" Text="Recon Owner" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtReconOwner" runat="server" ToolTip="txtReconOwner" CssClass="txt"
                                                                                                AutoCompleteType="Disabled">
                                                                                            </asp:TextBox>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="lblEODZero" runat="server" Text="EOD Zero" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <%--   OnSelectedIndexChanged="DropProductType_SelectedIndexChanged"--%>
                                                                                            <asp:DropDownList ID="ddlEODZero" runat="server" Width="155px" CssClass="ddl" ToolTip="EOD Zero"
                                                                                                AutoPostBack="true">
                                                                                                <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                                                <asp:ListItem Value="1" Text="Yes"></asp:ListItem>
                                                                                                <asp:ListItem Value="2" Text="No"></asp:ListItem>
                                                                                            </asp:DropDownList>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="Branch" runat="server" Text="Branch" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="TxtBranch" runat="server" ToolTip="Branch" CssClass="txt" AutoCompleteType="Disabled">
                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="District" runat="server" Text="District" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="TxtDistrict" runat="server" ToolTip="District" CssClass="txt" AutoCompleteType="Disabled">
                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="IFSCCode" runat="server" Text="IFSC Code" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="TxtIFSCCode" runat="server" ToolTip="IFSCCode" CssClass="txt" AutoCompleteType="Disabled">
                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="SolID" runat="server" Text="SolID" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="TxtSolID" runat="server" ToolTip="SolID" CssClass="txt" AutoCompleteType="Disabled">
                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="MICRCode" runat="server" Text="MICR Code" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="TxtMICRCode" runat="server" ToolTip="MICRCode" CssClass="txt" AutoCompleteType="Disabled">
                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                                                                font-family: Verdana;">* </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="State" runat="server" Text="State/UT" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="TxtState" runat="server" ToolTip="State/UT" CssClass="txt" AutoCompleteType="Disabled">
                                                                                            </asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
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
                                                                                        <asp:Button ID="btnFilter" OnClick="btnFilter_Click" runat="Server" Text="Filter"
                                                                                            CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                                                        </asp:Button>
                                                                                           <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
                                                                                           <ContentTemplate>
                                                                                           <asp:Button ID="Btnexport" runat="Server" OnClick="Btnexport_Click" Text="Export" CssClass="bluebtn"
                                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button> 
                                                                                           </ContentTemplate>
                                                                                          <Triggers>
                                                                                           <asp:PostBackTrigger ControlID="Btnexport" />
                                                                                           </Triggers>
                                                                                         </asp:UpdatePanel> 
                                                                                    </td>
                                                                                </tr>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                    <table>
                                                                      <tr align="center">
                                                                        <td>
                                                                            <asp:Label ID="Label1"  ForeColor="Brown" Font-Size="Medium" Font-Bold="true" Text="Search" runat="server" ></asp:Label>
                                                                            <asp:TextBox ID="Txtsearchfee" runat="server" Width="200px" Height="20px"   onkeyup="Search_Gridview(this)"></asp:TextBox>
                                                                        </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center">
                                                                                <div id="div2" style="overflow-x: scroll; position: relative; left: 2PX; width: 100%;
                                                                                    height: 300px; text-align: left;">
                                                                                    <asp:GridView ID="GridGLAccount" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                                                                        CellPadding="4" SowhHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found"
                                                                                        DataKeyNames="SNO" OnRowDataBound="GridGLAccount_RowDataBound" OnSelectedIndexChanged="GridGLAdd_SelectedIndexChanged">
                                                                                        <HeaderStyle Wrap="false" />
                                                                                        <Columns>
                                                                                            <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL NAME">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="STATE_UT" SortExpression="STATE_UT" HeaderText="STATE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="DISTRICT" SortExpression="DISTRICT" HeaderText="DISTRICT">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="BRANCH_NAME" SortExpression="BRANCH_NAME" HeaderText="BRANCH">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="IFSC_CODE" SortExpression="IFSC_CODE" HeaderText="IFSC CODE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="CREATED DATE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO"></asp:BoundField>
                                                                                            <asp:BoundField DataField="SOL_ID" SortExpression="SOL_ID" HeaderText="SOL ID"></asp:BoundField>
                                                                                            <asp:BoundField DataField="MICR_CODE" SortExpression="MICR_CODE" HeaderText="MICR CODE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="GL_CODE" SortExpression="GL_CODE" HeaderText="GL CODE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="GL_NAME" SortExpression="GL_NAME" HeaderText="GL NAME">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="GL_CLASSIFICATION" SortExpression="GL_CLASSIFICATION"
                                                                                                HeaderText="GL CLASSIFICATION"></asp:BoundField>
                                                                                            <asp:BoundField DataField="EOD_ZERO" SortExpression="EOD_ZERO" HeaderText="EOD ZERO">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="DEPARTMENT" SortExpression="DEPARTMENT" HeaderText="DEPARTMENT">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="RECON_OWNER" SortExpression="RECON_OWNER" HeaderText="RECON OWNER">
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
