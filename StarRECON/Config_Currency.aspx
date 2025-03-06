<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Currency.aspx.cs" Inherits="StarRecon.CurrencyConfig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function pageLoad() {
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var count = 1;
                if ($('#<%=ddlFinName.ClientID %>').val() == "0") {
                    Msg = Msg + count + '.Select Financial Name..!' + '\n';
                    count++;
                }
                if ($('#<%=txtCurCode.ClientID%>').val().trim() == "") {
                    Msg = Msg + count + '.Enter Currency Code..!' + '\n';
                    count++;
                }
                if ($('#<%=txtCurName.ClientID%>').val().trim() == "") {
                    Msg = Msg + count + '.Enter Currency Name..!' + '\n';
                    count++;
                }
                if ($('#<%=txtCurCountry.ClientID%>').val().trim() == "") {
                    Msg = Msg + count + '.Enter Currecy Country..!' + '\n';
                    count++;
                }
                if ($('#<%=txtCurAlias.ClientID %>').val().trim() == "") {
                    Msg = Msg + count + '.Enter Currency Abbreviation..!' + '\n';
                    count++;
                }
//                if ($('#<%=txtCurDesc.ClientID %>').val() == "") {
//                    Msg = Msg + count + '.Enter Currency Description..!' + '\n';
//                    count++;

                //                }

                $("#<%= txtCurName.ClientID %>").keypress(function (event) {                    
                    return isAlphabetic("#<%= txtCurName.ClientID %>", event);

                });
                $("#<%= txtCurCountry.ClientID %>").keypress(function (event) {
                    return isAlphabetic("#<%= txtCurCountry.ClientID %>", event);

                });
                $("#<%= txtCurAlias.ClientID %>").keypress(function (event) {
                    return isAlphabetic("#<%= txtCurAlias.ClientID %>", event);

                });
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
            $("#<%= btnDelete.ClientID %>").click(function () {
                // alert('hai');
                Msg = '';
                count = 1;

                if ($('#<%=ddlFinName.ClientID %>').val() == "0") {
                    Msg = Msg + count + '.Select Financial Name..!' + '\n';
                    count++;
                }
                if ($('#<%=txtCurName.ClientID%>').val() == "") {
                    Msg = Msg + count + '.Enter Currency Name..!' + '\n';
                    count++;
                }
                if ($('#<%=txtCurCountry.ClientID%>').val() == "") {
                    Msg = Msg + count + '.Enter Currecy Country..!' + '\n';
                    count++;
                }
                if ($('#<%=txtCurAlias.ClientID %>').val() == "") {

                    Msg = Msg + count + '.Enter Currency Abbreviation..!' + '\n';
                    count++;
                }
                if (($("#<%= ddlReason.ClientID %>").val() == "0") && ($("#<%= txtRemarks.ClientID %>").val() == "")) {
                    Msg = Msg + Count + '. Please select the Reason or Enter Remarks.' + '\n';
                    Count++;
                }

                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    //return true;
                    var result = confirm('Are you sure You want to Continue...!');
                return result;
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
                 <tr>
                            <td>
<%--                            <div id="divMsg" runat="server" style="position: absolute; top: 130px; left: 140px;
                width: 600px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblMsg" Visible="false" runat="server" Text="test" CssClass="lbl" Height="30px"
                                Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>--%>
                            
                            </td>
                            </tr>
                <tr class="ContainerHeader">
                    <td align="center">
                        Currency Configuration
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
                                                <div style="width: 100%; height: 50%;">
                                                    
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
                                                                                                                OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                                                                                            </asp:DropDownList>
                                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                * </font>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr style="display: none;">
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblCurId" runat="server" Text="CurID"  CssClass="lbl"
                                                                                                                ForeColor="Black"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtCurId" runat="server" ToolTip="CurID" CssClass="txt" AutoCompleteType="Disabled"
                                                                                                                onfocus="disableautocompletion(this.id);" MaxLength="100"></asp:TextBox><font style="color: Red;
                                                                                                                    font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">
                                                                                                                    * </font>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblCurCode" runat="server" Text="Code" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtCurCode" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                runat="server"  CssClass="txt" MaxLength="3" 
                                                                                                                ToolTip="Currency Code"></asp:TextBox> <%--onkeypress="return isNumeric(this,event);"--%>
                                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                * </font>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblCurName" runat="server" Text="Name" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtCurName" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                runat="server"  CssClass="txtUpper" MaxLength="50" onkeypress="return IsAlphaNumericc(event);"
                                                                                                                ToolTip="Currency Name"></asp:TextBox>
                                                                                                            <font style="color: Red; font-weight: bold;
                                                                                                                    font-size: 11px; font-family: Verdana;"> * </font>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblCurCountry" runat="server" Text="Country" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtCurCountry" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                runat="server"  CssClass="txtUpper" MaxLength="50" onkeypress="return isAlphabetic(this,event);"
                                                                                                                ToolTip="Country of the currency"></asp:TextBox>
                                                                                                            <font style="color: Red; font-weight: bold;
                                                                                                                    font-size: 11px; font-family: Verdana;"> * </font>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblCurAlias" runat="server" Text="Abbreviation" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtCurAlias" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                runat="server"  CssClass="txtUpper" MaxLength="10" onkeypress="return isAlphabetic(this,event);"
                                                                                                                ToolTip="Currency Abbreviation"></asp:TextBox>
                                                                                                            <font style="color: Red; font-weight: bold;
                                                                                                                    font-size: 11px; font-family: Verdana;"> * </font>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblCurDesc" runat="server" Text="Description" Width="79px" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtCurDesc" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                runat="server" Height="14px" CssClass="txtUpper" onkeypress="return isAlphabetic(this,event);"
                                                                                                                MaxLength="50" ToolTip="Currency Description" TextMode="MultiLine"></asp:TextBox>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblReason" runat="server" Text="Reason" Visible="False" 
                                                                            CssClass="lbl"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:DropDownList ID="ddlReason" runat="server" AutoCompleteType="Disabled" 
                                                                            Visible="False" onfocus="disableautocompletion(this.id);" 
                                                                            AutoPostBack="True"  CssClass="ddl" 
                                                                            ToolTip="Reason" onselectedindexchanged="ddlReason_SelectedIndexChanged" ></asp:DropDownList>
                                                                        
                                                                    </td>
                                                                </tr>
                                                                                                    <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblRemark" runat="server" Text="Remarks" Visible="False" 
                                                                            CssClass="lbl"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtRemarks" runat="server" AutoCompleteType="Disabled" 
                                                                            Visible="False" onfocus="disableautocompletion(this.id);"  CssClass="txt" 
                                                                            ToolTip="Remarks" MaxLength="50"></asp:TextBox>
                                                                            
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
                                                                                            <img src="Images/cureve_12.jpg" width="1" height="15" alt="">
                                                                                        </td>
                                                                                        <td>
                                                                                            <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="3" align="center">
                                                                                            <asp:Button ID="btnNew" OnClick="btnNew_Click" runat="server" Text="New" CssClass="bluebtn"
                                                                                                BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                            <asp:Button ID="btnEdit" OnClick="btnEdit_Click" runat="server" Text="Edit" CssClass="bluebtn"
                                                                                                BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                            <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="server" Text="Save" CssClass="bluebtn"
                                                                                                BackColor="Transparent" BorderStyle="None"
                                                                                                BorderColor="Transparent"></asp:Button>
                                                                                            <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="server" Text="Delete"
                                                                                                CssClass="redbtnbig" BackColor="Transparent"  BorderStyle="None" BorderColor="Transparent" />
                                                                                            <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                                                CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                            </asp:Button>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center">
                                                                                <div id="divCurrencyGrid" runat="server" style="overflow: auto; width: 910px; position: relative;">
                                                                                    <asp:GridView ID="grvCurrencyConfig" EmptyDataText="No Records Found" runat="server"
                                                                                        CssClass="mGrid" AutoGenerateColumns="False" Width="800px" Height="80px" GridLines="Vertical"
                                                                                         OnSelectedIndexChanged="grvCurrencyConfig_SelectedIndexChanged" 
                                                                                        onrowdatabound="grvCurrencyConfig_RowDataBound">
                                                                                        <Columns>
                                                                                           <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_ID" HeaderText="FINNAME">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="CUR_ID" SortExpression="CUR_ID" HeaderText="ID">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="CUR_CODE" SortExpression="CUR_CODE" HeaderText="CODE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="CUR_NAME" SortExpression="CUR_NAME" HeaderText="NAME">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="CUR_COUNTRY" SortExpression="CUR_COUNTRY" HeaderText="COUNTRY">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="CUR_ALIAS" SortExpression="CUR_ALIAS" HeaderText="ALIAS">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="CUR_DESC" HeaderText="CUR_DESC" SortExpression="DESC" />
                                                                                            <asp:BoundField ReadOnly="True" DataField="STATUS" SortExpression="STATUS"
                                                        HeaderText="STATUS"></asp:BoundField>
                                                        <asp:BoundField ReadOnly="True" DataField="MAKER_ID" SortExpression="STATUS"
                                                        HeaderText="MakerID"></asp:BoundField>
                                                        <asp:BoundField ReadOnly="True" DataField="CHECKER_ID" SortExpression="STATUS"
                                                        HeaderText="CheckerID"></asp:BoundField>
                                                        <asp:BoundField ReadOnly="True" DataField="CREATED_DATE" SortExpression="STATUS"
                                                        HeaderText="CREATED DATE"></asp:BoundField>
                                                        <asp:BoundField ReadOnly="True" DataField="AUTHORIZE_DATE" SortExpression="STATUS"
                                                        HeaderText="AUTHORIZE DATE"></asp:BoundField>
                                                         <asp:BoundField ReadOnly="True" DataField="REASON_CODE" SortExpression="REASON_CODE"
                                                        HeaderText="REASON"></asp:BoundField>
                                                         <asp:BoundField ReadOnly="True" DataField="REMARKS" SortExpression="REMARKS"
                                                        HeaderText="REMARK"></asp:BoundField>
                                                                                            <asp:CommandField ShowSelectButton="True" HeaderText="Select Edit/Delete">
                                                                                                <ItemStyle ForeColor="Black" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                            </asp:CommandField>
                                                                                            <asp:BoundField ReadOnly="true" DataField="DELETE_STATUS" SortExpression="DELETE_STATUS"
                                                                                            HeaderText="Delete Status"></asp:BoundField>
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
    </asp:UpdatePanel>
</asp:Content>
