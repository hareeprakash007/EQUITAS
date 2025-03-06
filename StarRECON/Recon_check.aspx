<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Recon_check.aspx.cs" Inherits="StarRecon.Recon_check" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {

        }

        function btnSave() {

        }
    </script>
    <style>
        .ind-container
        {
            text-align: center;
        }
        .indicator-button
        {
            display: inline-block;
            font-weight: bold;
            width: 17px;
            height: 17px;
            text-align: center;
            line-height: 16px;
            border-radius: 50%;
        }
        
        .indicator-button-green
        {
            background-color: green;
            color: white;
        }
        .indicator-button-red
        {
            background-color: red;
            color: white;
        }
        .indicator-button-yellow
        {
            background-color: #ff9e0c;
            color: black;
        }
        .mGrid td 
         {
       text-align: center;
     }
    </style>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="ContainerWrapper" style="height: 100%; width: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                         Recon Check
                    </td>
                </tr>
                <tr>
                 <td background="Images/cureve_06.jpg" id="tdLeft" runat="server" height="100%" valign="top"></td>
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
                                                            </td>
                                                        </tr>
                                                          <tr>
                                                            <td style="width: 100%;" align="center">
                 
                <center>
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr align="center">
                            <td align="center">
                                <asp:Label ID="lblmsg2" runat="server" Text="" CssClass="lblAlert" ForeColor="Red"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </center>
           
               </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center">
                                                                <div id="divMenuGrid" runat="server" style="overflow: auto; width: 910px; position: relative;">
                                                                    <asp:GridView ID="grvReconcheck" EmptyDataText="No Records Found" runat="server"
                                                                        CssClass="mGrid" AutoGenerateColumns="False" Width="800px" GridLines="Vertical"
                                                                        OnSelectedIndexChanged="grvReconcheck_SelectedIndexChanged" OnRowDataBound="grvReconcheck_RowDataBound" >
                                                                        <Columns>
                                                                            <asp:BoundField DataField="FIN_ID" SortExpression="FIN_ID" HeaderText="FIN ID">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="PROC_NAME" SortExpression="PROCESS_NAME" HeaderText="PROCESS NAME">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="TYPE" SortExpression="TYPE" HeaderText="TYPE">
                                                                            </asp:BoundField>
                                                                            <asp:TemplateField HeaderText="Error Reason">
                                                                                <ItemTemplate>
                                                                                    <asp:Button ID="btnreason" runat="server" style="width:100px; border-radius:25px; align-content:center; " Text="Error Reason" CssClass="bluebtn135" BackColor="transparent"
                                                                                        BorderStyle="None" BorderColor="transparent" CommandArgument="btnreason" OnClick="btnreason_Click"  />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                                 <asp:TemplateField HeaderText="Run Recon">
                                                                                <ItemTemplate>
                                                                                    <asp:Button ID="btnreconrun" runat="server" style="width:100px; border-radius:25px; text-align:center " Text="Run Recon" CssClass="bluebtn135" BackColor="transparent"
                                                                                        BorderStyle="None" BorderColor="transparent" CommandArgument="btnreconrun" OnClick="btnreconrun_Click" />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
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
                                </td>
                            </tr>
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
                                <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </center>
            </div>

                      <ajaxToolkit:ModalPopupExtender ID="ModalPopupViewFile" runat="server" TargetControlID="tdLeft"
                PopupControlID="PnlFileContent" CancelControlID="imgbtnCancel" BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="PnlFileContent" runat="server" BackColor="White" Height="500" Width="800px"
                Style="display: none">
                <table width="100%" style="width: 100%; height: 100%; border: 2px solid #247F9A;"
                    cellpadding="0" cellspacing="0">
                    <tr style="width: 100%; height: 5%; background-color: #247F9A;">
                        <td align="left">
                            &nbsp;&nbsp;&nbsp;<asp:Label ID="lblFileNameCaption" runat="server" CssClass="lbl"></asp:Label>
                        </td>
                        <td align="right">
                            <asp:ImageButton ID="imgbtnCancel" runat="server" AlternateText="Close" ImageUrl="~/Images/Close.png" />
                        </td>
                    </tr>
                    <tr style="background-color: #247F9A; width: 100%; height: 95%;">
                        <td colspan="3">
                            <asp:TextBox ID="txterror" EnableViewState="false" Wrap="false" runat="server"
                                Height="460" Width="800px" TextMode="MultiLine"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
