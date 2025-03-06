<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="BR_Rollback_txn.aspx.cs" Inherits="StarRecon.BR_Rollback_txn" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">

        function pageLoad() {
            $("#<%= txt_seq_no.ClientID %>").click(function () {
                $('#<%=lblMsg.ClientID%>').text('');
                return false;
            });

            $("#<%= btnRollback.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;

                if (Msg != '') {
                    $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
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
    
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="false"  UpdateMode="Conditional">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" CssClass="lbl" Font-Bold="True" Font-Size="13pt"
                            ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Transaction RollBack Process
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
                                    
                                    <table cellspacing="0" cellpadding="0" bgcolor="#ffffff" border="0" width="35%">
                                        <tr>
                                            <td>
                                                <img height="25" alt="" src="Images/cureve_01.jpg" width="10" />
                                            </td>
                                            <td align="left" width="100%" style="background-image: url(Images/cureve_03.jpg);
                                                background-repeat: repeat-x">
                                                <div style="width: auto" class="subTitle">
                                                    BR MATCHED ROLLBACK</div>
                                            </td>
                                            <td style="width: 15px">
                                                <img height="25px" alt="" src="Images/cureve_05.jpg" width="14" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="height: 35px" valign="top" background="Images/cureve_06.jpg">
                                                <img height="1" alt="" src="Images/cureve_06.jpg" width="10" />
                                            </td>
                                            <td style="height: 55px" align="center">
                                                <table width="100%" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="TXN_SEQ_LBL" runat="server" CssClass="lbl" Text="Transaction Sequence No" ToolTip="Select Date"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txt_seq_no" runat="server"  autocomplete="off"
                                                                    CssClass="txt" ToolTip="Transaction Sequence No" AutoPostBack="True"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        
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
                                            <td width="110px" align="center" colspan="4">
                                                <asp:Button ID="btnRollback" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn90" Text="Rollback" OnClick="btnRollback_Click" />
                                                 <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnCancel_Click" />
 
                                            </td>
                                         </tr>


                                            

                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td>
                     <br /><br />
                    </td>
                </tr>
                <tr style="display: none;" id="tdProgress">
                                    <td colspan="3">
                                        <img src="Images/HorizandalProgress.gif" alt="Progress" />
                                    </td>
                                </tr>
            </table>
        </ContentTemplate>
         <Triggers>
              <asp:AsyncPostBackTrigger ControlID="btnRollback" EventName="Click" />
              <asp:AsyncPostBackTrigger ControlID="btnCancel" EventName="Click" />
         </Triggers>
    </asp:UpdatePanel>
</asp:Content>
