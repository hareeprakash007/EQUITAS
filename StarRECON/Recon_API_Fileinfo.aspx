<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Recon_API_Fileinfo.aspx.cs" Inherits="StarRECON.Recon_API_Fileinfo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" src="Scripts/jquery.searchabledropdown.js"></script>
    <script type="text/javascript" language="javascript">

        function filterFunction() {
            $('#ContentPlaceHolder1_ddlRecontype').searchable();
        }
        
    </script>

    <script type="text/javascript">


                function pageLoad() {
                  $(document).ready(function () {
                    $("#<%= btnSave.ClientID %>").click(function () {
                        var Msg = '';
                        var Count = 1;
                        if ($("#<%= ddlRecontype.ClientID %>").val() == "0") {
                           // Msg = Msg + Count + '. Please select the Recontype' + '\n';
                            Msg = Msg +' Please select the Recontype' + '\n';
                            alert(Msg);
                            return false;
                            }
                            //Count++;

                            if ($("#<%= txtFilename.ClientID %>").val() == "") {
                                Msg = Msg + ' Please Enter the Filename.' + '\n';
                                alert(Msg);
                            return false;
                            }
                            //Count++;

                            if ($("#<%= txtCyclelist.ClientID %>").val() == "") {
                                Msg = Msg  + ' Please Enter the Cyclelist.' + '\n';
                                alert(Msg);
                            return false;
                            }
                            //Count++;

                             if ($("#<%= txtDateformat.ClientID %>").val() == "") {
                                 Msg = Msg + ' Please Enter the Dateformat.' + '\n';
                                 alert(Msg);
                             return false;
                             }
                             //Count++;

                             if ($("#<%= txtOrgfname.ClientID %>").val() == "") {
                                Msg = Msg + ' Please Enter the Orgfname.' + '\n';
                                alert(Msg);
                            return false;
                            }
                        else
                            return true;

                    });
                });
            }                
                                        
                                    
//                        if ($("#<%= txtFilename.ClientID %>").val() == "") {
//                            Msg = Msg + Count + '. Please Enter the Filename.' + '\n';
//                            Count++;
//                        }

//                        if ($("#<%= txtCyclelist.ClientID %>").val() == "") {
//                            Msg = Msg + Count + '. Please Enter the Cyclelist.' + '\n';
//                            Count++;
//                        }
//                        if ($("#<%= txtDateformat.ClientID %>").val() == "") {
//                            Msg = Msg + Count + '. Please Enter the Dateformat.' + '\n';
//                            Count++;
//                        }

//                        if ($("#<%= txtOrgfname.ClientID %>").val() == "") {
//                            Msg = Msg + Count + '. Please Enter the Orgfname.' + '\n';
//                            Count++;
//                        }



//                        if (Msg != '') {
//                            alert(Msg);
//                            return false;
//                        }
                      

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
                        RECON_API_FILEINFO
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
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblSNO" runat="server" Visible="false" Text="SNO" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtSNO" runat="server" Visible="false" CssClass="txt" ToolTip="SNO"></asp:TextBox>
                                                                
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblRecontype" runat="server" ToolTip="Recon Type" Text="Recon Type"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlRecontype" runat="server" CssClass="ddl" ToolTip="Recon Type"
                                                                    OnSelectedIndexChanged="ddlOnSelect_ReconType" AutoPostBack="true" onclick="filterFunction()">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblFilename" runat="server" ToolTip="File Name" Text="File Name" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFilename" runat="server" CssClass="txt" ToolTip="File Name"></asp:TextBox>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblCyclelist" runat="server" Text="CYCLE LIST" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtCyclelist" runat="server" CssClass="txt" ToolTip="CYCLE LIST"
                                                                    MaxLength="10"></asp:TextBox>
                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblEnable_Disable" runat="server" Text="ENABLE/DISABLE" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <%--<td>
                                                                <asp:RadioButton ID="RdEnable" runat="server" GroupName="Options" Text="ENABLE" />
                                                                <asp:RadioButton ID="RdDisable" runat="server" GroupName="Options" Text="DISABLE" />
                                                            </td>--%>
                                                            <%-- <td width="25%" align="center">
                                                            </td>--%>
                                                            <td>
                                                                <div id="divrblNumbers" runat="server" style="border: solid 1px #147594; width: 153px;">
                                                                    <asp:RadioButtonList ID="rdbfileStatus" runat="server" CssClass="rbl"  AutoPostBack="true"
                                                                        RepeatDirection="Horizontal" Height="10px" Width="150px">
                                                                        <asp:ListItem Text="ENABLE" Value="E" Selected="True"></asp:ListItem>
                                                                        <asp:ListItem Text="DISABLE" Value="D" ></asp:ListItem>
                                                                    </asp:RadioButtonList>
                                                                    </div>
                                                               
                                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblDateformat" runat="server" Text="DATE FORMAT" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtDateformat" runat="server" CssClass="txt" ToolTip="DATE FORMAT"
                                                    MaxLength="100"></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblOrgfname" runat="server" Text="ORG FNAME" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtOrgfname" runat="server" CssClass="txt" ToolTip="ORG FNAME" MaxLength="200"></asp:TextBox>
                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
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
                            <tr>
                                <td colspan="3" align="center">
                                    <asp:Button ID="btnNew" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                    <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                    <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                        CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"
                                        Height="27px" Width="106px"></asp:Button>
                                    <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                        CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"
                                        Height="27px" Width="67px"></asp:Button>
                                </td>
                            </tr>
                        </table>
                    </td>
                    </tr>
                    <tr>
                                <td align="center">
                                    <div id="RecAPIFInfoGrid" style="overflow: auto; position: relative; width: 800px; height: 220px;
                                        text-align: left;">
                                        <asp:GridView ID="grvRecAPIFInfo" runat="server" Width="700px" AutoGenerateColumns="False"
                                            GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvRecAPIFInfo_SelectedIndexChanged"
                                            EmptyDataText="No Records Found">
                                            <Columns>
                                                <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="RECON_TYPE" SortExpression="RECON_TYPE" HeaderText="RECON TYPE">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FILENAME" SortExpression="FILENAME" HeaderText="FILE NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CYCLE_LIST" SortExpression="CYCLE_LIST" HeaderText="CYCLE LIST">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ENABLE_DISABLE" SortExpression="ENABLE_DISABLE" HeaderText="ENABLE DISABLE">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DATE_FORMAT" SortExpression="DATE_FORMAT"
                                                    HeaderText="DATE FORMAT"></asp:BoundField>
                                                <asp:BoundField DataField="ORG_FNAME" SortExpression="ORG_FNAME"
                                                    HeaderText="ORG F NAME"></asp:BoundField>
                                                <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="SELECT FOR EDIT/DELETE"></asp:CommandField>
                                            </Columns>
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                    </table> </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
