<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_CounterInfo.aspx.cs" Inherits="StarRECON.Config_CounterInfo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language="javascript" type="text/javascript">

        function pageLoad() {






        }

        function Cassette1CalculateClaimAmt() {
            var Val1 = parseInt($('#<%= ddlCassette1.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette1Load.ClientID %>").val());
            var Val2 = parseInt($('#<%= ddlCassette1.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette1Dispensed.ClientID %>").val());
            var Val3 = parseInt($('#<%= ddlCassette1.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette1Remained.ClientID %>").val());
            var Val4 = parseInt($('#<%= ddlCassette1.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette1Fresh.ClientID %>").val());
            $("#<%= txtCassette1Sum.ClientID %>").val(Val1 + Val2 + Val3 + Val4);
            return false;
        }

        function Cassette2CalculateClaimAmt() {
            var Val1 = parseInt($('#<%= ddlCassette2.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette2Load.ClientID %>").val());
            var Val2 = parseInt($('#<%= ddlCassette2.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette2Dispensed.ClientID %>").val());
            var Val3 = parseInt($('#<%= ddlCassette2.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette2Remained.ClientID %>").val());
            var Val4 = parseInt($('#<%= ddlCassette2.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette2Fresh.ClientID %>").val());
            $("#<%= txtCassette2Sum.ClientID %>").val(Val1 + Val2 + Val3 + Val4);
            return false;
        }

        function Cassette3CalculateClaimAmt() {
            var Val1 = parseInt($('#<%= ddlCassette3.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette3Load.ClientID %>").val());
            var Val2 = parseInt($('#<%= ddlCassette3.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette3Dispensed.ClientID %>").val());
            var Val3 = parseInt($('#<%= ddlCassette3.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette3Remained.ClientID %>").val());
            var Val4 = parseInt($('#<%= ddlCassette3.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette3Fresh.ClientID %>").val());
            $("#<%= txtCassette3Sum.ClientID %>").val(Val1 + Val2 + Val3 + Val4);
            return false;
        }

        function Cassette4CalculateClaimAmt() {
            var Val1 = parseInt($('#<%= ddlCassette4.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette4Load.ClientID %>").val());
            var Val2 = parseInt($('#<%= ddlCassette4.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette4Dispensed.ClientID %>").val());
            var Val3 = parseInt($('#<%= ddlCassette4.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette4Remained.ClientID %>").val());
            var Val4 = parseInt($('#<%= ddlCassette4.ClientID %>').find("option:selected").text()) * parseInt($("#<%= txtCassette4Fresh.ClientID %>").val());
            $("#<%= txtCassette4Sum.ClientID %>").val(Val1 + Val2 + Val3 + Val4);
            return false;
        }



        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanelMBC" runat="server">
        <ContentTemplate>
            <center>
                <table bgcolor="#ffffff" cellpadding="0" cellspacing="0" border="0" align="center"
                    width="50%">
                    <tbody>
                        <tr>
                            <td>
                                <img height="25" alt="" src="Images/cureve_01.jpg" width="10" />
                            </td>
                            <td align="left" width="100%" style="background-image: url(Images/cureve_03.jpg);
                                background-repeat: repeat-x">
                            </td>
                            <td style="width: 15px">
                                <img height="25px" alt="" src="Images/cureve_05.jpg" width="10" />
                            </td>
                        </tr>
                        <tr>
                            <td style="height: 35px" valign="top" background="Images/cureve_06.jpg">
                                <img height="1" alt="" src="Images/cureve_06.jpg" width="10" />
                            </td>
                            <td style="height: 35px" align="center">
                                <table cellpadding="6" cellspacing="6" border="0" align="center" width="100%">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblFinName" runat="server" Text="Financial Name" CssClass="lbl" ForeColor="Black"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlFinName" runat="server" CssClass="ddl" ToolTip="Select Financial Name">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblTermName" runat="server" Text="Terminal Name" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlTerminal" runat="server" CssClass="ddl" ToolTip="Select Terminal Name"
                                                    AutoPostBack="true">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblNoOfCassette" runat="server" ToolTip="No Of Cassette" Text="No of Cassette"
                                                    CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlNoOfCassette" runat="server" CssClass="ddl" ToolTip="No Of Cassette">
                                                    <asp:ListItem>--Select--</asp:ListItem>
                                                    <asp:ListItem>0</asp:ListItem>
                                                    <asp:ListItem>1</asp:ListItem>
                                                    <asp:ListItem>2</asp:ListItem>
                                                    <asp:ListItem>3</asp:ListItem>
                                                    <asp:ListItem>4</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr style="background-color: Silver; font-weight: bold;" align="center">
                                            <td>
                                                <asp:Label ID="lblCassttedetails" runat="server" Text="Cassette Details" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblcounterdetails" runat="server" Text="Counter Details" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblloadedcount" runat="server" Text="Loaded Count" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lbldispensedcount" runat="server" Text="Dispensed Count" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblremainedcount" runat="server" Text="Remained Count" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblfreshloadcount" runat="server" Text="Fresh Load Count" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblSum" runat="server" Text="Sum Amount" CssClass="lbl"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label6" runat="server" ToolTip="Terminal Location" Text="Cassette 1"
                                                    CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlCassette1" runat="server" Width="185px" CssClass="ddl" ToolTip="Cassette 1"
                                                    onchange="return Cassette1CalculateClaimAmt();">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette1Load" runat="server" Text="0" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette1CalculateClaimAmt();" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette1Dispensed" runat="server" Text="0" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette1CalculateClaimAmt();" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette1Remained" runat="server" Text="0" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette1CalculateClaimAmt();" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette1Fresh" runat="server" Text="0" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette1CalculateClaimAmt();" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette1Sum" runat="server" Text="0" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette1CalculateClaimAmt();" onkeypress="return isNumeric(this,event);" Enabled="false" ReadOnly="true" Font-Bold="true"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label7" runat="server" Text="Cassette 2" Width="105px" CssClass="lbl"
                                                    ForeColor="Black"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlCassette2" runat="server" Width="185px" CssClass="ddl" ToolTip="Cassette 2"
                                                    onchange="return Cassette2CalculateClaimAmt();">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette2Load" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette2CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette2Dispensed" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette2CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette2Remained" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette2CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette2Fresh" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette2CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette2Sum" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette2CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                     Enabled="false" ReadOnly="true" Font-Bold="true"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label8" runat="server" Text="Cassette 3" Width="105px" CssClass="lbl"
                                                    ForeColor="Black"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlCassette3" runat="server" Width="185px" CssClass="ddl" ToolTip="Cassette 3"
                                                    onchange="return Cassette3CalculateClaimAmt();">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette3Load" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette3CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette3Dispensed" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette3CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette3Remained" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette3CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette3Fresh" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette3CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette3Sum" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette3CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                     Enabled="false" ReadOnly="true" Font-Bold="true"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label9" runat="server" Text="Cassette 4" Width="105px" CssClass="lbl"
                                                    ForeColor="Black"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlCassette4" runat="server" Width="185px" CssClass="ddl" ToolTip="Cassette 4"
                                                    onchange="return Cassette4CalculateClaimAmt();">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette4Load" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette4CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette4Dispensed" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette4CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette4Remained" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette4CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette4Fresh" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette4CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                    MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCassette4Sum" runat="server" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                    onblur="return Cassette4CalculateClaimAmt();" Text="0" onkeypress="return isNumeric(this,event);"
                                                     Enabled="false" ReadOnly="true" Font-Bold="true"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <%--  </table>
                                            </td>
                                        </tr>--%>
                                    </tbody>
                                </table>
                            </td>
                            <td style="width: 15px; height: 35px" background="Images/cureve_08.jpg">
                            </td>
                        </tr>
                        <tr>
                            <td style="height: 15px">
                                <img height="15" alt="" src="Images/cureve_11.jpg" width="10" />
                            </td>
                            <td style="height: 15px" background="Images/cureve_12.jpg">
                                <img height="15" src="Images/cureve_12.jpg" width="1" />
                            </td>
                            <td style="width: 15px; height: 15px">
                                <img height="15" alt="" src="Images/cureve_14.jpg" width="14" />
                            </td>
                        </tr>
                        <tr>
                            <td align="center" colspan="2">
                                <asp:Button ID="btnUserSave" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                    BorderStyle="None" CssClass="bluebtn" Text="Save" />
                                <asp:Button ID="btnUserEdit" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                    BorderStyle="None" CssClass="bluebtn" Text="Edit" />
                                <asp:Button ID="btnUserCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                    BorderStyle="None" BorderColor="Transparent" />
                            </td>
                        </tr>
                    </tbody>
                </table>
            </center>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
