<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="ResponseCodes.aspx.cs" Inherits="StarRecon.ResponseCodes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#<%=grvResponseCode.ClientID %>').Scrollable();
        }
)
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <center>
                <table class="ContainerWrapper" style="height: 100%; width: 80%;" border="0px solid #000001;">
                    <tr class="ContainerHeader">
                        <td align="center" style="width: 10%;">
                            Response Code
                        </td>
                    </tr>
                    <tr>
                        <td class="ContainerMargin">
                            <table class="Container" style="height: 100%; width: 100%;">
                                <tr>
                                    <td style="height: 20%;" align="center">
                                        <asp:Label ID="lblEntity" CssClass="lbl" Font-Size="17px" Font-Bold="true" Font-Names="Times New Roman"
                                            Text="Entity" runat="server"></asp:Label>
                                        <asp:DropDownList ID="ddlEntity" runat="server" AutoPostBack="true" CssClass="ddl"
                                            OnSelectedIndexChanged="ddlEntity_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 80%;">
                                        <div style="position: relative; overflow: auto; height: 400px; width: 830px;" align="center">
                                            <asp:GridView ID="grvResponseCode" runat="server" Width="800px" CssClass="mGrid"
                                                AutoGenerateColumns="False" CellPadding="4" GridLines="Vertical" OnRowDataBound="grvResponseCode_RowDataBound">
                                                <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                                                <RowStyle CssClass="gridRowStyle" Wrap="True" />
                                                <Columns>
                                                    <asp:BoundField DataField="Code" HeaderText="Code" />
                                                    <asp:BoundField DataField="Value" HeaderText="Value" />
                                                    <asp:TemplateField HeaderText="Response">
                                                        <ItemStyle Width="50px" />
                                                        <ItemTemplate>
                                                            <asp:DropDownList ID="ddlResponse" Width="100px" runat="server">
                                                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                <asp:ListItem Text="Good" Value="G"></asp:ListItem>
                                                                <asp:ListItem Text="Bad" Value="B"></asp:ListItem>
                                                                <asp:ListItem Text="Exception" Value="E"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="Response_Status" HeaderText="Response_Status" />
                                                </Columns>
                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                <RowStyle CssClass="td" Wrap="true" />
                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                            </asp:GridView>
                                        </div>
                                    </td>
                                </tr>
                               <tr>
                                    <td align="center">
                                        <asp:Button ID="btnSave" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                            BorderStyle="None" CssClass="bluebtn" Text="Save" ToolTip="Save" OnClick="btnSave_Click" />
                                        <asp:Button ID="btnCancel" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                            BorderStyle="None" Visible="true" CssClass="redbtn" Text="Cancel" ToolTip="Cancel"
                                            OnClick="btnCancel_Click" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                     
                </table>
            </center>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
